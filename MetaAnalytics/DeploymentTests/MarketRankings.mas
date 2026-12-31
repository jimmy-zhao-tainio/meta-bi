balance = revenue * (market - revenue)
balanced = top 1 shop by balance with ties
wholeScore = revenue * (world - revenue)
unrestricted = top 1 shop by wholeScore with ties

combined = revenue[shop: balanced]
control = revenue[shop: unrestricted]
reduced = sum(revenue by selected shop)
rounded = sum(round(revenue, 2) by selected shop)
show local, balance, combined, control, reduced, rounded by shop in balanced

rest(set chosen) = (selected shop) except chosen
high = top 2 shop by marketShare with ties
low = bottom 2 shop by marketShare with ties
middle = high intersect low
outside = rest(middle)
covered = high union low

outerAmount = revenue[shop: outside]
outerMean = mean(revenue by shop in outside)
allCovered = sum(revenue by shop in covered)
input cost: Number
rate = cost / revenue
marketRate = rate[shop: selected]
outerRate = rate[shop: outside]
typicalRate = mean(rate by shop in outside)
show local, market, one(middle), outerAmount, outerMean, count(covered), allCovered,
     marketRate, outerRate, typicalRate by shop in outside

here = current(shop)
identity = one(here)
peers = revenue[shop: rest(here)]
width = count(here)
inside = count(here intersect middle)
centre = inside[shop: selected]
remaining = inside[shop: outside]
chosen = width[shop: selected]
available = width[shop: all]
exclusive = identity[shop: outside]
check = sum(identity by shop in outside)
show identity, peers, width, inside, centre, remaining, chosen, available, exclusive, check by shop
