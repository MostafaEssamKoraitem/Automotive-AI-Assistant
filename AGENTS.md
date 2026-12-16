# Automotive AI Assistant

اقرأ [القواعد العامة](TEAM.md) و[خطة التسليم](MILESTONES.md) قبل البدء.

المساعد يقرأ حالة الأمر من API الورشة والسياسات من فهرس مستقل. لا ينفذ تعديلات. اختبره بموفر محلي حتمي ثم قيّم الموفر الفعلي منفصلًا. أي استهلاك مدفوع يحتاج ميزانية متفقًا عليها.

Actor → Policy → Tool / Evidence → Model → Citation check → UI

## S11 • مصادر مصرح بها ومستندات بإصدارات

- [AI01 • موصل الورشة المقيد](BACKLOG.md#ai01)
- [AI02 • تحميل سياسات الورشة](BACKLOG.md#ai02)
- [AI03 • استرجاع بإسناد](BACKLOG.md#ai03)

## S12 • إجابة مسندة وتقييم وتجربة عرض

- [AI04 • إجابة قابلة للتحقق](BACKLOG.md#ai04)
- [AI05 • تقييم وتكلفة](BACKLOG.md#ai05)
- [AI06 • تسليم مساعد القراءة](BACKLOG.md#ai06)


Read [engineering rules](TEAM.md) before edits. Use [TRACKER.md](TRACKER.md) and update the evidence column after verification. The offline sample is not a completed backlog item.
AI01 requires AutoSphere AS03 and AS15. Verify both in the sibling repository.

## Delivery rules for v0.2

Resolve authorized scope server-side. Apply ACL filters to both retrieval paths and revalidate before output. Never put raw prompts, customer records or secrets in traces. Keep workshop tools read-only. No paid provider by default.

Read [product](PRODUCT.md), [milestones](MILESTONES.md) and the task before coding. Keep controllers thin. Use EF Core LINQ projections and cancellation for reads. Put domain invariants in C# and database constraints. Include reviewed migration SQL and an upgrade/restore test. Use OpenAPI, typed errors and scoped authorization. Require idempotency keys for side effects and If-Match on mutable versions. Cover Angular loading, empty, denied and retry states. Run dotnet run --project PolicyChecks.csproj and the API smoke check. Record what actually ran in TRACKER. Never mark a story complete from a sample.

- [AI07 • استرجاع عربي وإنجليزي](BACKLOG.md#ai07)
- [AI08 • سحب المستند وإبطال الذاكرة](BACKLOG.md#ai08)
- [AI09 • التحقق من الإسناد والامتناع](BACKLOG.md#ai09)
- [AI10 • تسليم الحالة لموظف](BACKLOG.md#ai10)
- [AI11 • حد التكلفة واستمرارية الخدمة](BACKLOG.md#ai11)
- [AI12 • بوابة تقييم الإصدار](BACKLOG.md#ai12)
