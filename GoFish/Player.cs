using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GoFish
{
    public class Player
    {
        public static Random random = new Random();
        

        private List<Card> hand = new List<Card>();
        /// <summary>
        /// The cards in the player's hand
        /// </summary>
        public IEnumerable<Card> Hand => hand;

        private List<Values> books = new List<Values>();
        /// <summary>
        /// The books that the player has pulled out
        /// </summary>
        public IEnumerable<Values> Books => books;

        public readonly string Name;

        public Player(string name)
        {
            Name = name;
        }

        public Player(string name, IEnumerable<Card> cards) //Vai ser usado só para os testes unitários
        {
            Name = name;
            hand.AddRange(cards);
        }

        /// <summary>
        /// Pluralize a word, adding "s" if a value isn't equal to 1
        /// </summary>
        /// <param name="s">Amount things</param>
        /// <returns>nothing or s for pluralize a word</returns>
        public string S(int s) => s == 1 ? "" : "s";

        public string Status() => $"{Name} has {hand.Count()} card{S(hand.Count())} and {books.Count()} book{S(books.Count())}.";

        /// <summary>
        /// Gets up to five cards from the stock
        /// </summary>
        /// <param name="Stock">Stock to get the next hand from</param>
        public void GetNextHand(Deck Stock)
        {
            for (int i = 0; i < 5; i++)
                hand.Add(Stock.Deal(0));
        }

        /// <summary>
        /// If I have any cards that match the value, return them. If I run out of cards, get the next hand drom the deck.
        /// </summary>
        /// <param name="value">Value I'm asked for</param>
        /// <param name="deck">Deck to draw my next hand from</param>
        /// <returns>The cards that were pulled out of the other players's hand</returns>
        public IEnumerable<Card> DoYouHaveAny(Values value, Deck deck)
        {
            IEnumerable<Card> CardsToPass = Hand.Where(v => v.Value == value);
            if (CardsToPass.Any()) {
                var newHand = Hand.Where(v => v.Value != value).ToList();
                hand.Clear();
                hand.AddRange(newHand);
                Console.WriteLine($"Te dou {CardsToPass.Count()} cartas com o valor {value}");
            }
            else
            {
                Console.WriteLine("Não tenho nenhuma carta com esse valor.");
                GetNextHand(deck);
            }
            return CardsToPass;
        }

        /// <summary>
        /// When the player receives cards from another player, adds them to the hand
        /// </summary>
        /// <param name="cards">Cards from another player to add</param>
        public void AddCardsAndPullOutBooks(IEnumerable<Card> cards)
        {
            hand.AddRange(cards);
            var book = from card in hand
                       group card by card.Value into valueGroup
                       orderby valueGroup.Key
                       select valueGroup;

            foreach (var valueGroup in book)
            {
                if (valueGroup.Count() >= 4)
                {
                    books.Add(valueGroup.Key);
                    foreach (var card in valueGroup)
                        hand.Remove(card);
                }
            }
        }

        /// <summary>
        /// Draws a card from the stock and add it to the player's hand
        /// </summary>
        /// <param name="Stock">Stock to drawn a card from</param>
        public void DrawCard(Deck Stock)
        {
            hand.Add(Stock.Deal(0));
        }

        /// <summary>
        /// Gets a random value from the players's hand
        /// </summary>
        /// <returns>The value of a randomly selected card int the player's hand</returns>
        public Values RandomValueFromHand() => hand[random.Next(hand.Count())].Value;

        public override string ToString() 
        {
            return Name;
        }
    }
}
