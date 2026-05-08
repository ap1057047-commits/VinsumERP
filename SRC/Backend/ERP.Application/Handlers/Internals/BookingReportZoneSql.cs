namespace ERP.Application.Handlers.Internals;

internal static class BookingReportZoneSql
{
    internal static string GetSummarySql() =>
        @"
SELECT
    Zone = ISNULL(BM.NEW_ZONE, 'UNKNOWN'),
    TotalDockets = COUNT_BIG(1),
    TotalPackages = SUM(CONVERT(BIGINT, ISNULL(D.TOTAL_PCS, 0))),
    TotalActualWeight = SUM(ISNULL(D.ACTUALWEIGHT, 0)),
    TotalAmount = SUM(ISNULL(D.Total_Charge, 0))
FROM DWB_DATA D WITH (NOLOCK)
LEFT JOIN BRANCH_MASTER BM WITH (NOLOCK) ON D.ORIGIN = BM.BRANCH_CODE
WHERE ISNULL(D.DELETED, 'N') <> 'Y'
  AND (@Zone IS NULL OR @Zone = '' OR BM.NEW_ZONE = @Zone)
GROUP BY ISNULL(BM.NEW_ZONE, 'UNKNOWN')
ORDER BY Zone;";

    internal static string GetDetailSql(bool limitRows)
    {
        var topClause = limitRows ? "TOP (200)" : string.Empty;

        return $@"
SELECT {topClause}
    Zone = ISNULL(BM.NEW_ZONE, ''),
    DocketNo = CAST(D.DWBNO AS VARCHAR(20)),
    DocketDate = FORMAT(D.DWB_DATE, 'dd-MMM-yyyy'),
    Origin = D.ORIGIN,
    Destination = D.DESTINATION,
    Packages = CAST(ISNULL(D.TOTAL_PCS, 0) AS INT),
    ActualWeight = ISNULL(D.ACTUALWEIGHT, 0),
    Amount = ISNULL(D.Total_Charge, 0),
    Status = CASE WHEN D.DELIVERY_TIME IS NULL THEN 'In Transit' ELSE 'Delivered' END
FROM DWB_DATA D WITH (NOLOCK)
LEFT JOIN BRANCH_MASTER BM WITH (NOLOCK) ON D.ORIGIN = BM.BRANCH_CODE
WHERE ISNULL(D.DELETED, 'N') <> 'Y'
  AND (@Zone IS NULL OR @Zone = '' OR BM.NEW_ZONE = @Zone)
ORDER BY D.DWB_DATE DESC, D.DWBNO DESC;";
    }
}

