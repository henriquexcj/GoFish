using GoFish;

namespace GoFishTests
{
    [TestClass]
    public sealed class PlayerTests
    {
        [TestMethod]
        public void TestGetNextHand()
        {
            var player = new Player("Owen", new List<Card>());
            player.GetNextHand(new Deck());

            CollectionAssert.AreEqual(
                new Deck().Take(5).Select(card => card.ToString()).ToList(),
                player.Hand.Select(card => card.ToString()).ToList());
        }

        [TestMethod]
        public void TestDoYouHaveAny()
        {
            IEnumerable<Card> cards = new List<Card>()
            {
                new Card(Suits.Spades, Values.Jack),
                new Card(Suits.Clubs, Values.Three),
                new Card(Suits.Hearts, Values.Three),
                new Card(Suits.Diamonds, Values.Four),
                new Card(Suits.Diamonds, Values.Three),
                new Card(Suits.Clubs, Values.Jack)
            };

            var player = new Player("Owen", cards);

            var threes = player.DoYouHaveAny(Values.Three, new Deck())
                .Select(Card => Card.ToString())
                .ToList();

            CollectionAssert.AreEqual(new List<string>()
            {
                "Three of Diamonds",
                "Three of Clubs",
                "Three of Hearts",
            }, threes);

            Assert.AreEqual(3, player.Hand.Count());

            var jacks = player.DoYouHaveAny(Values.Jack, new Deck())
                .Select(Card => Card.ToString())
                .ToList();

            CollectionAssert.AreEqual(new List<string>()
            {
                "Jack of Clubs",
                "Jack of Spades",
            }, jacks);

            var hand = player.Hand.Select(Card => Card.ToString()).ToList();
            CollectionAssert.AreEqual(new List<string>() { "Four of Diamonds" }, hand);

            Assert.AreEqual("Owen has 1 card and 0 book.", player.Status());
        }

        [TestMethod]
        public void TestAddCardsAndPullOutBooks()
        {
            IEnumerable<Card> cards = new List<Card>() 
            {
                new Card(Suits.Spades, Values.Jack),
                new Card(Suits.Clubs, Values.Three),
                new Card(Suits.Hearts, Values.Jack),
                new Card(Suits.Hearts, Values.Three),
                new Card(Suits.Diamonds, Values.Four),
                new Card(Suits.Diamonds, Values.Jack),
                new Card(Suits.Clubs, Values.Jack)
            };

            var player = new Player("Owen", cards);

            Assert.AreEqual(0, player.Books.Count());

            var cardsToAdd = new List<Card>()
            {
                new Card(Suits.Diamonds, Values.Three),
                new Card(Suits.Spades, Values.Three)
            };
            player.AddCardsAndPullOutBooks(cardsToAdd);

            var books = player.Books.ToList();
            CollectionAssert.AreEqual(new List<Values>() { Values.Three, Values.Jack }, books);

            var hand = player.Hand.Select(card => card.ToString()).ToList();
            CollectionAssert.AreEqual(new List<string>() { "Four of Diamonds"}, hand);

            Assert.AreEqual("Owen has 1 card and 2 books.", player.Status());
        }

        [TestMethod]
        public void TestDrawCards()
        {
            var player = new Player("Owen", new List<Card>());
            player.DrawCard(new Deck());
            Assert.AreEqual(1, player.Hand.Count());
            Assert.AreEqual("Two of Diamonds", player.Hand.First().ToString());
        }

        [TestMethod]
        public void TestRandomValueFromHand()
        {
            var player = new Player("Owen", new List<Card>());
            
            Player.random = new MockRandom() { ValueToReturn = 0 };
            Assert.AreEqual("Two", player.RandomValueFromHand().ToString());
            Player.random = new MockRandom() { ValueToReturn = 16 };
            Assert.AreEqual("Five", player.RandomValueFromHand().ToString());
            Player.random = new MockRandom() { ValueToReturn = 51 };
            Assert.AreEqual("Ace", player.RandomValueFromHand().ToString());
        }
    }

    public class MockRandom : System.Random
    {
        public int ValueToReturn;
        public override int Next() => ValueToReturn;
        public override int Next(int maxValue) => ValueToReturn;
        public override int Next(int minValue, int maxValue) => ValueToReturn;
    }
}
