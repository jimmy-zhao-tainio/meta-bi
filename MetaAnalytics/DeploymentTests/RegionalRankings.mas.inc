penetration = revenue / revenue[region: all]
first = top 1 shop by penetration with ties
lastShop = bottom 1 shop by penetration with ties
band = round(penetration, 0)
highestBand = top 1 shop by band with ties
pickOne = top 1 shop by band
lowestOne = bottom 1 shop by band

atFirst = revenue[shop: first]
atLast = revenue[shop: lastShop]
earned = sum(profit by shop in first)
inBand = revenue[shop: highestBand]
exactHigh = revenue[shop: pickOne]
exactLow = revenue[shop: lowestOne]

show atFirst, atLast, earned, inBand, exactHigh, exactLow, count(highestBand), one(first) by region across year

typical = mean(revenue by selected shop)
fixedWinner = typical[region: strongest]
perShop = mean(revenue[region: strongest] by selected shop)
lastTypical = typical[year: previous(year)]
currentWinnerThen = lastTypical[region: strongest]
priorWinnerThen = fixedWinner[year: previous(year)]
show fixedWinner, perShop, currentWinnerThen, priorWinnerThen by year across shop
show fixedWinner, perShop by shop

inWinner = revenue[region: strongest]
order bySales = shop by revenue desc within year
order byBest = shop by inWinner desc within year
aheadFixed = revenue[bySales - 1][region: strongest]
aheadLocal = inWinner[byBest - 1]
show aheadFixed, aheadLocal by year across shop

priorRevenue = revenue[year: previous(year)]
lastForCurrent = priorRevenue[region: strongest]
lastForPrior = inWinner[year: previous(year)]
show lastForCurrent, lastForPrior by year across shop

depth = if grouped(shop) then 2 else if grouped(region) then 1 else 0
periodCell = grouped(year) and grouped(quarter)
summaryProfit = if grouped(shop) then missing else profit
scopeSize = count(current(shop))
regionKey = one(current(region))
show revenue, depth, periodCell, summaryProfit, scopeSize, regionKey
    by region, shop
    across year, quarter
    where year in 2025..2025
    keep margin > 0
    order shop by revenue desc within region
    subtotal region
    total

unreported = missing profit
show profit by year across quarter keep unreported and grouped(quarter)

hurdle = revenue / 10
show profit, hurdle by year across quarter keep profit > hurdle

ahead(measure x, value anchor) = sum((if x > anchor then 1 else 0) by selected shop)
follow(measure x, measure anchor) = sum((if x > anchor then 1 else 0) by selected shop)
steps(value a, value b) = sum((if revenue > b and b > a then 1 else 0) by selected shop)
climb(value start) = sum(steps(start, revenue) by selected shop)
hold(value group) = mean(revenue[shop: group] by selected region)
choose(set group) = mean(revenue[shop: group] by selected region)
difference(value base) = sum((if revenue > base then revenue - base else 0) by selected shop)

better = ahead(revenue, revenue)
again = follow(revenue, revenue)
chains = climb(revenue)
locked = hold(leaders)
reranked = choose(leaders)
excess = difference(revenue)
show revenue, better, again, chains, locked, reranked, excess by region across shop

input salesRows: Sales
onlyShop = filtered(shop)
flows = filtered(salesRows)
noShop = flows[shop: all]
noRegion = flows[region: all]
cleared = flows[shop: all, region: all]
forced = flows[shop: leaders]
show onlyShop, flows, noShop, noRegion, cleared, forced by region, shop subtotal region total

requested = onlyShop[shop: selected]
displayed = grouped(shop)
show onlyShop, requested, displayed by shop

repeatAt(value group) = sum(revenue[shop: group] by selected shop)
followAt(set group) = sum(revenue[shop: group] by selected shop)
nearest(value target) = revenue[shop: bottom 1 shop by (revenue - target) * (revenue - target) with ties]
repeated = repeatAt(current(shop))
moved = followAt(current(shop))
halfway = nearest(revenue / 2)
otherShops = (selected shop) except current(shop)
others = repeatAt(otherShops)
show revenue, better, repeated, moved, halfway, others, locked, reranked by shop

observe(value reading) = {
    amount: reading
    chance: probability(normal(reading, 1) > reading)
}
observed = observe(revenue)
show observed, onlyShop, flows by year across quarter

fixedKeys = sum(regionKey by selected shop)[region: strongest]
visitedKeys = sum(regionKey[region: strongest] by selected shop)
ranked = top 1 shop by regionKey with ties
peerCount = count(current(shop))[shop: ranked][region: strongest]
show fixedKeys, visitedKeys, peerCount by shop
