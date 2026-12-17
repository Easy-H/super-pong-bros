const { onRequest } = require("firebase-functions/v2/https");
const { onSchedule } = require("firebase-functions/v2/scheduler");
const { initializeApp } = require("firebase-admin/app");
const { getAuth } = require("firebase-admin/auth");
const { getDatabase } = require("firebase-admin/database");
const { getFirestore, FieldPath } = require("firebase-admin/firestore");
const { randomUUID } = require("node:crypto");
const { grace, indexAt, endsAt, credits, compare, canSubmit } = require("./policy");

const app = initializeApp();
const db = getFirestore();
const season = index => db.collection("rankingSeasons").doc(String(index));
const allTime = db.collection("rankingAllTime");
const profile = uid => db.collection("rankingProfiles").doc(uid);
const top = collection => collection.orderBy("score", "desc")
    .orderBy("submittedAt").orderBy(FieldPath.documentId()).limit(20);

class RequestError extends Error {
    constructor(status, message) {
        super(message);
        this.status = status;
    }
}

async function uidFor(req) {
    try {
        const token = req.get("Authorization")?.match(/^Bearer (.+)$/)?.[1];
        return (await getAuth().verifyIdToken(token)).uid;
    } catch {
        throw new RequestError(401, "Sign-in required");
    }
}

async function legacy() {
    const snapshot = await getDatabase(app, "https://superpongbros-default-rtdb.firebaseio.com").ref("SeasonLeaders/Season1").once("value");
    return Object.entries(snapshot.val() || {}).flatMap(([userId, row]) =>
        Number.isSafeInteger(row?.score) && row.score > 0
            ? [{ userId, displayName: String(row.displayName || userId), score: row.score, submittedAt: 0 }]
            : []).sort(compare).slice(0, 20);
}

async function readBoard(selection, now) {
    const current = Math.max(-1, indexAt(now));
    const index = selection === "current" ? current : Number(selection);
    let scores;
    let state = "final";
    if (selection === "legacy") {
        scores = await legacy();
    } else if (selection === "all") {
        const [old, modern] = await Promise.all([legacy(), top(allTime).get()]);
        const merged = [...old, ...modern.docs.map(doc => doc.data())].sort(compare);
        const seen = new Set();
        scores = merged.filter(row => {
            if (seen.has(row.userId)) return false;
            seen.add(row.userId);
            return true;
        }).slice(0, 20);
    } else if (selection === "current" && index < 0) {
        scores = [];
        state = "upcoming";
    } else {
        if (!Number.isSafeInteger(index) || index < 0 || index > current ||
            (selection !== "current" && (typeof selection !== "string" || !/^\d+$/.test(selection))))
            throw new RequestError(400, "Unknown season");
        const ref = season(index);
        const metadata = await ref.get();
        const board = await top(ref.collection("scores")).get();
        scores = board.docs.map(doc => doc.data());
        state = now < endsAt(index) ? "active" : metadata.data()?.settled ? "final" : "settling";
    }

    return { scores, state, current, index: Number.isFinite(index) ? index : -1,
        serverTime: now, endsAt: state === "upcoming" ? endsAt(-1) : index >= 0 ? endsAt(index) : 0 };
}

async function submit(uid, body, now) {
    const { runId, score, displayName } = body;
    if (typeof runId !== "string" || !/^[0-9a-f-]{36}$/.test(runId) ||
        !Number.isInteger(score) || score < 0 || score > 2147483647 ||
        typeof displayName !== "string" || !displayName.trim() || displayName.length > 20)
        throw new RequestError(400, "Invalid result");

    const run = db.collection("rankingRuns").doc(runId);
    await db.runTransaction(async tx => {
        const ticket = (await tx.get(run)).data();
        if (!ticket || ticket.uid !== uid) throw new RequestError(403, "Unknown run");
        if (ticket.submitted) return;

        const ref = season(ticket.index);
        const best = ref.collection("scores").doc(uid);
        const historicalBest = allTime.doc(uid);
        const totals = profile(uid).collection("credits").doc(String(ticket.index));
        const [metadata, personal, historical, total] = await tx.getAll(ref, best, historicalBest, totals);
        if (metadata.data()?.settled || !canSubmit(ticket, now))
            throw new RequestError(410, "Submission deadline passed");

        const row = { userId: uid, score, displayName, submittedAt: now };
        if (score > 0 && (!personal.exists || compare(row, personal.data()) < 0)) tx.set(best, row);
        if (score > 0 && (!historical.exists || compare(row, historical.data()) < 0)) tx.set(historicalBest, row);
        tx.set(totals, { credits: (total.data()?.credits || 0) + credits(score) });
        tx.update(run, { submitted: true });
    });
    return {};
}

exports.ranking = onRequest({ cors: true }, async (req, res) => {
    try {
        if (req.method !== "POST") throw new RequestError(405, "POST required");
        const body = req.body || {};
        if (body.action === "board") return res.json(await readBoard(body.selection, Date.now()));

        const uid = await uidFor(req);
        const now = Date.now();
        const index = indexAt(now);
        if (body.action === "start") {
            if (index < 0) throw new RequestError(409, "Season has not started");
            const runId = randomUUID();
            await db.collection("rankingRuns").doc(runId).create({ uid, index, startedAt: now });
            return res.json({ runId });
        }
        if (body.action === "submit") return res.json(await submit(uid, body, now));
        if (body.action === "profile") {
            const ref = profile(uid);
            const [total, awards] = await Promise.all([
                ref.collection("credits").doc(String(index)).get(), ref.collection("awards").get()
            ]);
            return res.json({ current: index, credits: total.data()?.credits || 0,
                awards: awards.docs.map(doc => doc.data()).sort((a, b) => b.index - a.index) });
        }
        throw new RequestError(400, "Unknown action");
    } catch (error) {
        if (!error.status) console.error(error);
        res.status(error.status || 500).json({ error: error.status ? error.message : "Ranking unavailable" });
    }
});

exports.settleRanking = onSchedule("every 5 minutes", async () => {
    const cursor = db.collection("rankingSystem").doc("settlement");
    for (let count = 0; count < 48; count++) {
        const advanced = await db.runTransaction(async tx => {
            const index = (await tx.get(cursor)).data()?.next || 0;
            if (Date.now() < endsAt(index) + grace) return false;

            const ref = season(index);
            if (!(await tx.get(ref)).data()?.settled) {
                const winners = await tx.get(top(ref.collection("scores")).limit(3));
                winners.docs.forEach((doc, position) => {
                    const rank = position + 1;
                    tx.set(profile(doc.id).collection("awards").doc(String(index)),
                        { index, rank, champion: rank === 1 });
                });
                tx.set(ref, { settled: true });
            }
            tx.set(cursor, { next: index + 1 });
            return true;
        });
        if (!advanced) break;
    }
});
