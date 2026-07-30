[PXMergeAttributes(Method = MergeMethod.Merge)]
[PXUIField(DisplayName = "Sales Person", Required = true)]
protected virtual void SOLine_SalesPersonID_CacheAttached(PXCache cache)
{
}

protected virtual void _(Events.RowPersisting<SOLine> e)
{
    if (e.Row == null) return;
    if (e.Operation == PXDBOperation.Delete) return;

    if (e.Row.SalesPersonID == null)
    {
        e.Cache.RaiseExceptionHandling<SOLine.salesPersonID>(
            e.Row, null,
            new PXSetPropertyException("Sales Person is required.", PXErrorLevel.Error));

        throw new PXRowPersistingException(
            typeof(SOLine.salesPersonID).Name, null, "Sales Person is required.");
    }
}
