using CzuProjekt.Logic;
using CzuProjekt.Models;
using System;
using System.Diagnostics;
using System.Drawing;

namespace CzuProjekt
{
    public partial class Form1 : Form
    {
        private List<Deck> decks = new();
        private Deck? curDeck = null;
        private string? curAttribute = null;

        public Form1()
        {
            InitializeComponent();

            lv_attribute_draw.Columns.Add("Name", 80);
            lv_attribute_draw.Columns.Add("Count", 70);
            lv_attribute_draw.Columns.Add("Chance to draw", 70);

            SetupDrawDesign();

            LoadDecks();
        }

        private void SetupDrawDesign()
        {
            lb_symbol1.Location = new Point(8, 8);

            lb_symbol2.Location = new Point(
                p_draw.ClientSize.Width - lb_symbol2.Width - 8,
                p_draw.ClientSize.Height - lb_symbol2.Height - 8
            );

            lb_name.Location = new Point(
                (p_draw.ClientSize.Width - lb_name.Width) / 2,
                6
            );

            lb_rank.Location = new Point(
                (p_draw.ClientSize.Width - lb_rank.Width) / 2,
                (p_draw.ClientSize.Height - lb_rank.Height) / 2
            );

            lb_type.Location = new Point(
                (p_draw.ClientSize.Width - lb_type.Width) / 2,
                p_draw.ClientSize.Height - lb_type.Height - 6
            );
        }


        private void LoadDecks()
        {
            decks = DeckLoader.LoadAll();

            cb_deck_select.DataSource = decks;
            cb_deck_select.DisplayMember = "Name";
            //cb_deck_select.SelectedIndex = -1;

            for(int i = 0; i < decks.Count; i++)
            {
                Debug.WriteLine($"{decks[i].Name} = {decks[i].Cards.Count}");
            }
        }

        private void cb_deck_select_SelectedIndexChanged(object sender, EventArgs e)
        {
            curDeck = cb_deck_select.SelectedItem as Deck;

            if(curDeck == null)
                return;

            DeckDrawer.SetNewDeck(curDeck);
            UpdateSelectDeckUI();
        }

        private void UpdateSelectDeckUI()
        {
            Deck deck = DeckDrawer.GetDrawDeck();
            lb_fullDeckCount.Text = $"{GlobalConsts.fullDeckCountText}{deck.Cards.Count}";

            cb_attribute_select.DataSource = deck.Stats.GetAttributes();
            //cb_attribute_select.SelectedIndex = -1;
        }

        private void cb_attribute_select_SelectedIndexChanged(object sender, EventArgs e)
        {
            curAttribute = cb_attribute_select.SelectedItem as string;

            if(curAttribute == null || curDeck == null)
                return;

            Dictionary<string, List<Card>> attributeCards = curDeck.Stats.Get(curAttribute);
            int cardCount = curDeck.Cards.Count();

            lb_attributeCount.Text = $"{GlobalConsts.fullDeckCountText}{attributeCards.Count()}";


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


        private void btn_draw_Click(object sender, EventArgs e)
        {
            Card? drawnCard = DeckDrawer.DrawCard();
            if(drawnCard == null)
            {
                return;
            }

            lb_name.Text = drawnCard.Attributes.TryGetValue(GlobalConsts.Card.Name, out string? name) ? name : "";
            lb_type.Text = drawnCard.Attributes.TryGetValue(GlobalConsts.Card.Type, out string? type) ? type : "";
            lb_rank.Text = drawnCard.Attributes.TryGetValue(GlobalConsts.Card.Rank, out string? rank) ? rank : "";
            lb_symbol1.Text = drawnCard.Attributes.TryGetValue(GlobalConsts.Card.Symbol, out string? symbol1) ? symbol1 : "";
            lb_symbol2.Text = drawnCard.Attributes.TryGetValue(GlobalConsts.Card.Symbol, out string? symbol2) ? symbol2 : "";

            string? color = drawnCard.Attributes.TryGetValue(GlobalConsts.Card.Color, out string? value) ? value : "";
            p_draw_color.BackColor = string.IsNullOrEmpty(color) ? Color.Gainsboro : Color.FromName(color);

            UpdateSelectDeckUI();
        }

        private void btn_reset_Click(object sender, EventArgs e)
        {
            DeckDrawer.ResetDrawDeck();
            UpdateSelectDeckUI();
        }
    }
}
