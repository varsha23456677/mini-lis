# Approved database design — addenda

The 24-table design is approved. These three rules are part of that design. They are not implemented in Phase 1, because `AuditLogs`, `PatientIdentifiers`, and `LabReports` are not created yet.

## AuditLogs change payloads

`AuditLogs.ChangesJson` stores a list of field changes:

```json
{
  "changes": [
    { "field": "PhoneNumber", "before": "555-0100", "after": "555-0199" }
  ]
}
```

Before and after values are included only for ordinary business fields such as a phone number, order status, or test name.

The writer must omit these fields, regardless of casing:

- `Password`
- `PasswordHash`
- `Token`
- `RefreshToken`
- `Secret`
- `Authorization`
- `ConnectionString`
- `NationalId`
- `IdentifierValue`

A change to a patient identifier is recorded as an action such as `PatientIdentifierChanged`, with the identifier type only. The identifier value is not written to `ChangesJson`, application logs, or ProblemDetails responses.

## Patient identifiers

A patient does not need a national identification number. `Patients` has no required national-id column. `PatientIdentifiers` is optional: a patient may have zero rows.

When a row exists, `Value` is required for that row and `IdentifierType` plus `Value` stays unique. Access to the value is limited to authorized staff when authentication is added. List endpoints do not return it. Detail responses that must show it later mask all but the last four characters for roles that do not need the full value.

## Released reports

A `LabReports` row is insert-only. Its snapshot, number, version, and release time are never updated.

Version 1 has `PreviousReportId` null. An amendment inserts a new row. `PreviousReportId` points at the immediately previous report for the same order, uses `ON DELETE NO ACTION`, and is unique so a report has at most one successor.

The original report row remains in the table and remains readable.
