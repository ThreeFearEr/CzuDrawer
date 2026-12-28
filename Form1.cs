using CzuProjekt.Logic;
using CzuProjekt.Models;

namespace CzuProjekt
{
    public partial class Form1 : Form
    {
        // Stores all available decks and the currently selected deck and attribute.
        private List<Deck> decks = new();
        private Deck? curDeck = null;
        private string? curAttribute = null;

        public Form1()
        {
            InitializeComponent();

            // Set up columns for displaying attribute statistics.
            SetupAttribueColumns();

            // Set the initial positions of card labels.
            SetupDrawDesign();

            // Load available decks from JSON files.
            LoadDecks();
        }

        /// <summary>
        /// Adds columns to attribute_draw list view.
        /// </summary>
        private void SetupAttribueColumns()
        {
            lv_attribute_draw.Columns.Add("Name", 80);
            lv_attribute_draw.Columns.Add("Count", 70);
            lv_attribute_draw.Columns.Add("Chance to draw", 70);
        }

        /// <summary>
        /// Sets the positions of labels displayed on the drawn card.
        /// </summary>
        private void SetupDrawDesign()
        {
            // Position the first symbol in the top-left corner.
            lb_symbol1.Location = new Point(8, 8);

            // Position the second symbol in the bottom-right corner.
            lb_symbol2.Location = new Point(
                p_draw.ClientSize.Width - lb_symbol2.Width - 8,
                p_draw.ClientSize.Height - lb_symbol2.Height - 8
            );

            // Center the card name horizontally at the top.
            lb_name.Location = new Point(
                (p_draw.ClientSize.Width - lb_name.Width) / 2,
                6
            );

            // Center the card rank.
            lb_rank.Location = new Point(
                (p_draw.ClientSize.Width - lb_rank.Width) / 2,
                (p_draw.ClientSize.Height - lb_rank.Height) / 2
            );

            // Center the card type horizontally at the bottom.
            lb_type.Location = new Point(
                (p_draw.ClientSize.Width - lb_type.Width) / 2,
                p_draw.ClientSize.Height - lb_type.Height - 6
            );
        }

        /// <summary>
        /// Loads all available decks and displays them in the deck selection ComboBox.
        /// </summary>
        private void LoadDecks()
        {
            decks = DeckLoader.LoadAll();

            cb_deck_select.DataSource = decks;
            cb_deck_select.DisplayMember = "Name";
        }

        /// <summary>
        /// Handles selecting a deck from the ComboBox.
        /// </summary>
        private void cb_deck_select_SelectedIndexChanged(object sender, EventArgs e)
        {
            curDeck = cb_deck_select.SelectedItem as Deck;

            if(curDeck == null)
                return;

            // Initialize the deck drawing system with the selected deck.
            DeckDrawer.SetNewDeck(curDeck);

            UpdateSelectDeckUI();
        }

        /// <summary>
        /// Updates the displayed deck information and available attributes.
        /// </summary>
        private void UpdateSelectDeckUI()
        {
            Deck deck = DeckDrawer.GetDrawDeck();

            lb_fullDeckCount.Text = $"{GlobalConsts.FullDeckCountText}{deck.Cards.Count}";

            cb_attribute_select.DataSource = deck.Stats.GetAttributes();
        }

        /// <summary>
        /// Handles selecting an attribute and displays its statistics.
        /// </summary>
        private void cb_attribute_select_SelectedIndexChanged(object sender, EventArgs e)
        {
            curAttribute = cb_attribute_select.SelectedItem as string;

            if(curAttribute == null || curDeck == null)
                return;

            UpdateAttributeStats();
        }

        /// <summary>
        /// Displays the card counts and drawing probabilities for each attribute value.
        /// </summary>
        private void UpdateAttributeStats()
        {
            Dictionary<string, List<Card>> attributeCards = curDeck!.Stats.Get(curAttribute!);
            lb_attributeCount.Text = $"{GlobalConsts.FullDeckCountText}{attributeCards.Count}";
            int cardCount = curDeck.Cards.Count;

            lv_attribute_draw.Items.Clear();

            foreach(var cardList in attributeCards)
            {
                int count = cardList.Value.Count;
                double probability = (double)count / cardCount * 100;

                var item = new ListViewItem(cardList.Key);
                item.SubItems.Add(count.ToString());
                item.SubItems.Add($"{probability:F2}%");

                lv_attribute_draw.Items.Add(item);
            }
        }

        /// <summary>
        /// Draws a card and updates the card display.
        /// </summary>
        private void btn_draw_Click(object sender, EventArgs e)
        {
            Card? drawnCard = DeckDrawer.DrawCard();

            if(drawnCard == null)
                return;

            DisplayCard(drawnCard);

            UpdateSelectDeckUI();
        }

        /// <summary>
        /// Updates the card display with the drawn card's attributes and color.
        /// </summary>
        private void DisplayCard(Card card)
        {
            // Display the card's name, type, rank and symbols.
            lb_name.Text = card.Attributes.TryGetValue(GlobalConsts.Card.Name, out string? name) ? name : "";
            lb_type.Text = card.Attributes.TryGetValue(GlobalConsts.Card.Type, out string? type) ? type : "";
            lb_rank.Text = card.Attributes.TryGetValue(GlobalConsts.Card.Rank, out string? rank) ? rank : "";
            lb_symbol1.Text = card.Attributes.TryGetValue(GlobalConsts.Card.Symbol, out string? symbol1) ? symbol1 : "";
            lb_symbol2.Text = card.Attributes.TryGetValue(GlobalConsts.Card.Symbol, out string? symbol2) ? symbol2 : "";

            // Update the card's background color.
            string? color = card.Attributes.TryGetValue(GlobalConsts.Card.Color, out string? value) ? value : "";
            p_draw_color.BackColor = string.IsNullOrEmpty(color) ? Color.Gainsboro : Color.FromName(color);
        }

        /// <summary>
        /// Resets the deck and restores all cards for drawing.
        /// </summary>
        private void btn_reset_Click(object sender, EventArgs e)
        {
            DeckDrawer.ResetDrawDeck();

            UpdateSelectDeckUI();
        }
    }
}