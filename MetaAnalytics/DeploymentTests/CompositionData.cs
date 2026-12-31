namespace MetaAnalytics.DeploymentTests;

internal static class CompositionData
{
    // Buyer 2 has two late, damaged orders worth 2 each. Buyer 1's separate
    // incidents add 1 to the wider set, giving (4 + 1) / 2 per buyer.
    // Delivery order is 7,2,1,5,6,3,4. The last two deliveries share a date.
    internal static readonly object?[][] IncidentBefore = [[1,2,1,4,2.5,.5,1,null,"6 days",1,null,3]];

    // Buyer 1 is no longer late. Buyer 4 joins buyer 2 with a single order
    // meeting both conditions. Buyer 3 has separate incidents, so the mean is (4 + 1 + 1) / 3.
    // The new fourth delivery is 8. Order 4 becomes the eighth delivery.
    internal static readonly object?[][] IncidentAfter = [[2,3,1,5,2,2d/3,1,null,"7 days",2,3,2.5]];

    // The shop totals start at 80,100,120,150,200,350 and change to
    // 100,120,150,150,180,200,350. In units of median minus minimum,
    // 190 is 1 and 0.8 above the centre. Use standard normal table values.
    internal static readonly object?[][] OutlookBefore = [[135,55,.15865525393145705,.8413447460685429,1,null]];
    internal static readonly object?[][] OutlookAfter = [[150,50,.2118553985833967,.7881446014166034,1,null]];

    // The fields in finish order are 4,3,5,1,2,6 and 6,2,1,5,3,4.
    // Race 1 puts bib 12 ahead of bib 32 with equal times. The latter's
    // five times are 11,12,12,15,19, putting 12 below the mean by 9/5.
    // Consecutive gaps are (-,1,1,0,3,4) and (-,0,2,2,3,4). The leader
    // contributes no gap. A tie contributes zero and counts in the mean.
    internal static readonly object?[][] StandingBefore =
    [
        [1,1,32,12,12,0,0,5,69d/5,-9d/5,9d/5,9d/5],
        [1,2,32,23,21,2,4,5,118d/5,-3d/5,7d/4,11d/5],
        [2,1,14,15,12,3,6,4,14.5,.5,2,9d/5],
        [2,2,14,21,21,0,0,4,22.5,-1.5,4d/3,11d/5],
        [3,1,25,11,10,1,2,4,11.25,-.25,2d/3,9d/5],
        [3,2,25,28,25,3,6,4,27,1,11d/4,11d/5],
        [4,1,8,10,null,null,null,3,11,-1,1,9d/5],
        [4,2,8,32,28,4,8,3,85d/3,11d/3,3,11d/5],
        [5,1,12,12,11,1,2,5,12,0,5d/4,9d/5],
        [5,2,12,25,23,2,4,5,129d/5,-4d/5,11d/5,11d/5],
        [6,1,13,19,15,4,8,3,46d/3,11d/3,7d/3,9d/5],
        [6,2,13,21,null,null,null,3,65d/3,-2d/3,1,11d/5]
    ];

    // After corrections the fields are 6,4,3,5,1,2 and 2,4,1,5,3,6.
    // Race 2 still has six riders. Rider 6 has no time, so the last three
    // windows contain four, three and two known times respectively.
    // Gaps in the revised order are (-,1,1,1,0,3) and (-,2,0,2,3,-).
    internal static readonly object?[][] StandingAfter =
    [
        [1,1,32,12,12,0,0,4,12.5,-.5,5d/4,6d/5],
        [1,2,32,23,23,0,0,5,24,-1,7d/4,7d/4],
        [2,1,14,15,12,3,6,3,13,2,4d/3,6d/5],
        [2,2,14,21,null,null,null,3,67d/3,-4d/3,1,7d/4],
        [3,1,25,11,10,1,2,5,54d/5,.2,3d/4,6d/5],
        [3,2,25,28,25,3,6,4,76d/3,8d/3,5d/3,7d/4],
        [4,1,8,10,9,1,2,4,10.5,-.5,1,6d/5],
        [4,2,8,23,21,2,4,4,23,0,4d/3,7d/4],
        [5,1,12,12,11,1,2,5,12,0,6d/5,6d/5],
        [5,2,12,25,23,2,4,5,24.75,.25,7d/4,7d/4],
        [6,1,13,9,null,null,null,3,10,-1,1,6d/5],
        [6,2,13,null,28,null,null,3,26.5,null,2.5,7d/4]
    ];

    // Both events have six entries even when the last rider has no time.
    internal static readonly object?[][] SlotsBefore = [[1,10,11,6,null],[2,21,21,6,null]];
    internal static readonly object?[][] SlotsAfter = [[1,9,10,6,null],[2,21,23,6,null]];

    // Two seats. The joint leaders of race 2 initially fit. After refresh
    // rider 1 ties for second but arrives later in the feed than rider 4.
    internal static readonly object?[][] CutBefore =
    [
        [1,1,0,0,0],[1,2,0,0,0],[2,1,0,0,0],[2,2,1,1,0],
        [3,1,1,1,0],[3,2,0,0,0],[4,1,1,1,0],[4,2,0,0,0],
        [5,1,0,0,0],[5,2,0,0,0],[6,1,0,0,0],[6,2,1,1,0]
    ];

    internal static readonly object?[][] CutAfter =
    [
        [1,1,0,0,0],[1,2,1,0,23],[2,1,0,0,0],[2,2,1,1,0],
        [3,1,0,0,0],[3,2,0,0,0],[4,1,1,1,0],[4,2,1,1,0],
        [5,1,0,0,0],[5,2,0,0,0],[6,1,1,1,0],[6,2,0,0,0]
    ];

    // Rider, race, clock place and position, field place and position,
    // first and second time, preceding clock place, mean clock place.
    // Clock order is 4,3,1,5,2,6 and 2,6,1,5,3,4. The tied times give
    // places 1,2,3,3,5,6 and 1,1,3,4,5,6. Bib reverses both pairs in field.
    internal static readonly object?[][] CompetitionBefore =
    [
        [1,1,3,3,4,4,10,11,2,20d/6],
        [1,2,3,3,3,3,21,21,1,20d/6],
        [2,1,5,5,5,5,10,11,3,20d/6],
        [2,2,1,1,2,2,21,21,null,20d/6],
        [3,1,2,2,2,2,10,11,1,20d/6],
        [3,2,5,5,5,5,21,21,4,20d/6],
        [4,1,1,1,1,1,10,11,null,20d/6],
        [4,2,6,6,6,6,21,21,5,20d/6],
        [5,1,3,4,3,3,10,11,3,20d/6],
        [5,2,4,4,4,4,21,21,3,20d/6],
        [6,1,6,6,6,6,10,11,5,20d/6],
        [6,2,1,2,1,1,21,21,1,20d/6]
    ];

    // Clock order becomes 6,4,3,1,5,2 and 2,4,1,5,3,6. The places are
    // 1,2,3,4,4,6 and 1,2,2,4,5,6. Rider 6 has no time in race 2 but
    // still contributes sixth place and follows the fifth-placed rider.
    internal static readonly object?[][] CompetitionAfter =
    [
        [1,1,4,4,5,5,9,10,3,20d/6],
        [1,2,2,3,3,3,21,23,2,20d/6],
        [2,1,6,6,6,6,9,10,4,20d/6],
        [2,2,1,1,1,1,21,23,null,20d/6],
        [3,1,3,3,3,3,9,10,2,20d/6],
        [3,2,5,5,5,5,21,23,4,20d/6],
        [4,1,2,2,2,2,9,10,1,20d/6],
        [4,2,2,2,2,2,21,23,1,20d/6],
        [5,1,4,5,4,4,9,10,4,20d/6],
        [5,2,4,4,4,4,21,23,2,20d/6],
        [6,1,1,1,1,1,9,10,null,20d/6],
        [6,2,6,6,6,6,21,23,5,20d/6]
    ];
}
