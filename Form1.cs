using System;
using System.Diagnostics;
using CzuProjekt.Logic;
using CzuProjekt.Models;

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
            
            lv_attribute_draw.Columns.Add("Unique name", 80);
            lv_attribute_draw.Columns.Add("Count in deck", 70);
            lv_attribute_draw.Columns.Add("Chance to draw", 70);

            LoadDecks();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }



        private void label1_Click(object sender, EventArgs e)
        {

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
            Deck deck = DeckDrawer.GetFullDeck();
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

        private void lv_attribute_draw_SelectedIndexChanged(object sender, EventArgs e)
        {
            Debug.WriteLine("eh when?");
        }
    }
}
