namespace GameService.Services.GameBuilderService;

using GameService.Model.CardCatalog;
using GameService.Services.GameLogicService.CardEffects;
using GameService.Model.Fields;

public static class ChanceCardData
{
    public static Dictionary<int, CardDefinition> Build() => new()
    {
        [1]  = new CardDefinition(1,  "Idi na Start", new AdvanceToGoEffect()),
        [2]  = new CardDefinition(2,  "Idi do Pirota", new AdvanceToFieldEffect(14)),
        [3]  = new CardDefinition(3,  "Idi do Kragujevca", new AdvanceToFieldEffect(24)),
        [4]  = new CardDefinition(4,  "Idi do najbližeg mesta za plaćanje (Vodovod/Elektrodistribucija)",
                                       new AdvanceToNearestFieldEffect<UtilityField>()),
        [5]  = new CardDefinition(5,  "Idi do najbližeg Nacionalnog parka",
                                       new AdvanceToNearestFieldEffect<NationalParkField>()),
        [6]  = new CardDefinition(6,  "Banka ti isplaćuje dividendu od 50", new ReceiveMoneyEffect(50)),
        [7]  = new CardDefinition(7,  "Kartica za izlazak iz zatvora", new GetOutOfJailFreeEffect(), Keepable: true),
        [8]  = new CardDefinition(8,  "Vrati se 3 polja unazad", new GoBackSpacesEffect(3)),
        [9]  = new CardDefinition(9,  "Idi u zatvor", new GoToJailEffect()),
        [10] = new CardDefinition(10, "Opšte popravke: 25 po kući, 100 po hotelu", new GeneralRepairsEffect(25, 100)),
        [11] = new CardDefinition(11, "Kazna za brzu vožnju, plati 15", new PayMoneyEffect(15)),
        [12] = new CardDefinition(12, "Idi do Novog Sada", new AdvanceToFieldEffect(37)),
        [13] = new CardDefinition(13, "Idi do Beograda", new AdvanceToFieldEffect(39)),
        [14] = new CardDefinition(14, "Izabran si za predsednika odbora, plati svakom igraču 50",
                                       new PayEachPlayerEffect(50)),
        [15] = new CardDefinition(15, "Sazrela je tvoja stambena obveznica, pokupi 150", new ReceiveMoneyEffect(150)),
        [16] = new CardDefinition(16, "Osvojio si nagradu na kvizu, pokupi 100", new ReceiveMoneyEffect(100)),
    };
}