const assert = require("node:assert/strict");
const test = require("node:test");
const { indexAt, endsAt, grace, canSubmit, credits, compare } = require("./policy");

test("seasons include the start and exclude the 72-hour end", () => {
    const start = Date.UTC(2026, 11, 17);
    assert.equal(indexAt(start - 1), -1);
    assert.equal(indexAt(start), 0);
    assert.equal(endsAt(0) - start, 72 * 3600000);
    assert.equal(indexAt(endsAt(0) - 1), 0);
    assert.equal(indexAt(endsAt(0)), 1);
});

test("a last-millisecond run keeps its season for the full grace period", () => {
    const end = endsAt(0);
    const run = { index: 0, startedAt: end - 1 };
    assert.equal(canSubmit(run, end), true);
    assert.equal(canSubmit(run, end + 24 * 3600000 - 1), true);
    assert.equal(canSubmit(run, end + grace), false);
    assert.equal(canSubmit({ ...run, startedAt: end }, end), false);
});

test("ties use submission time and then UID", () => {
    const row = (userId, score, submittedAt) => ({ userId, score, submittedAt });
    const scores = [row("b", 500, 3), row("c", 500, 2), row("a", 500, 3), row("d", 600, 9)];
    assert.deepEqual(scores.sort(compare).map(score => score.userId), ["d", "c", "a", "b"]);
});

test("play credits increase by one every 500 points and cap at ten", () => {
    assert.deepEqual([0, 499, 500, 999, 1000, 4999, 5000, 9000].map(credits), [0, 0, 1, 1, 2, 9, 10, 10]);
});
