# Read-only, bilingual retrieval with verifiable evidence

M1 and M2 cover v0.1. M3 to M5 are v0.2 targets. Sprint IDs are ordering labels. Estimates are provisional. All product work remains planned.

## M1 • AI01–AI03 • Scoped sources

Exit evidence — Verify AS03 and AS15 first. No unauthorized chunk reaches generation.

## M2 • AI04–AI06 • Grounded answers

Exit evidence — Unanswerable fixtures abstain and citations resolve to the tested version.

## M3 • AI07–AI08 • Fresh retrieval

Exit evidence — Revoked evidence stays hidden during index lag.

## M4 • AI09–AI10 • Safe abstention

Exit evidence — Unsupported claims blocked. Handoffs require deliberate user action.

## M5 • AI11–AI12 • Budget and quality

Exit evidence — Zero scope leaks and Recall@5 of at least 90% per language on answerable cases.

## Release review

Resolve authorized scope server-side. Apply ACL filters to both retrieval paths and revalidate before output. Never put raw prompts, customer records or secrets in traces. Keep workshop tools read-only. No paid provider by default.

Record dataset, hardware, concurrency, p50/p95, SQL reads and failed requests. Repeat three times with identical fixtures. Investigate any p95 regression above 15% before promotion. Include a restore rehearsal, owner and stop condition. Separate synthetic evidence from live results.

See [task contracts](BACKLOG.md) and [evidence](TRACKER.md).
