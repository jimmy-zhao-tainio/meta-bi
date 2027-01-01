stored {
    domain Year(key YearKey: Int32)
    role year: Year
    source Sales(key id: Int64, YearKey: Year, RevenueAmount: Int64, ProfitAmount: Int64)
        by year = YearKey

    revenue = sum(Sales.RevenueAmount)
    profit = sum(Sales.ProfitAmount)
}
