
public record TradeOffer(
    IReadOnlyList<int> OfferedPropertyIds,
    int OfferedMoney,
    IReadOnlyList<int> RequestedPropertyIds,
    int RequestedMoney);