const duration = 72 * 3600000;
const grace = 24 * 3600000;
const epoch = Date.UTC(2026, 11, 17);
const indexAt = now => Math.floor((now - epoch) / duration);
const endsAt = index => epoch + (index + 1) * duration;
const canSubmit = (run, now) => indexAt(run.startedAt) === run.index &&
    now >= run.startedAt && now < endsAt(run.index) + grace;
const credits = score => Math.min(10, Math.floor(score / 500));
const compare = (a, b) => b.score - a.score || a.submittedAt - b.submittedAt ||
    Buffer.compare(Buffer.from(a.userId), Buffer.from(b.userId));

module.exports = { grace, indexAt, endsAt, credits, compare, canSubmit };
