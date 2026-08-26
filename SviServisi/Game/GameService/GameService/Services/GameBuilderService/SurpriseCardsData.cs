using GameService.Services.GameLogicService.CardEffects;
using GameService.Model.CardCatalog;

namespace GameService.Services.GameBuilderService;

public static class SurpriseCardsData
{
    public static Dictionary<int, CardDefinition> Build() => new()
    {
        [1]  = new CardDefinition(1,  "Idi na Start", new AdvanceToGoEffect()),
        [2]  = new CardDefinition(2,  "Greška banke u tvoju korist, pokupi 200", new ReceiveMoneyEffect(200)),
        [3]  = new CardDefinition(3,  "Doktorski računi, plati 50", new PayMoneyEffect(50)),
        [4]  = new CardDefinition(4,  "Od prodaje akcija dobijaš 50", new ReceiveMoneyEffect(50)),
        [5]  = new CardDefinition(5,  "Kartica za izlazak iz zatvora", new GetOutOfJailFreeEffect(), Keepable: true),
        [6]  = new CardDefinition(6,  "Idi u zatvor", new GoToJailEffect()),
        [7]  = new CardDefinition(7,  "Veče opere, pokupi 50 od svakog igrača", new CollectFromEachPlayerEffect(50)),
        [8]  = new CardDefinition(8,  "Sazreo je tvoj fond za odmor, primi 100", new ReceiveMoneyEffect(100)),
        [9]  = new CardDefinition(9,  "Povraćaj poreza, pokupi 20", new ReceiveMoneyEffect(20)),
        [10] = new CardDefinition(10, "Tvoj je rođendan, pokupi 10 od svakog igrača", new CollectFromEachPlayerEffect(10)),
        [11] = new CardDefinition(11, "Sazrelo je tvoje životno osiguranje, pokupi 100", new ReceiveMoneyEffect(100)),
        [12] = new CardDefinition(12, "Plati bolničke troškove, 100", new PayMoneyEffect(100)),
        [13] = new CardDefinition(13, "Plati školarinu, 50", new PayMoneyEffect(50)),
        [14] = new CardDefinition(14, "Primi konsultantski honorar, 25", new ReceiveMoneyEffect(25)),
        [15] = new CardDefinition(15, "Popravka ulice: 40 po kući, 115 po hotelu", new GeneralRepairsEffect(40, 115)),
        [16] = new CardDefinition(16, "Osvojio si drugu nagradu na takmičenju lepote, pokupi 10", new ReceiveMoneyEffect(10)),
        [17] = new CardDefinition(17, "Nasledio si 100", new ReceiveMoneyEffect(100)),
    };
}