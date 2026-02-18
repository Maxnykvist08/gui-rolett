using System.Security.Cryptography;

using Timer = System.Windows.Forms.Timer;

namespace gui_rolett
{

   

    public partial class Form1 : Form
    {

        //lista av alla frames av hjulet.
        private List<string> frames = new List<string>(new String[] { "01rolett kopiera0", "02rolett kopiera26", "03rolett kopiera3", "04rolett kopiera35", "05rolett kopiera12", "06rolett kopiera28" , "07rolett kopiera7", "08rolett kopiera29", "09rolett kopiera18", "10rolett kopiera22"
        , "11rolett kopiera9", "12rolett kopiera31", "13rolett kopiera14","14rolett kopiera20" , "15rolett kopiera1", "16rolett kopiera33", "17rolett kopiera16" , "18rolett kopiera24", "19rolett kopiera5" , "20rolett kopiera10", "21rolett kopiera23", "22rolett kopiera8", "23rolett kopiera30", "24rolett kopiera11" , "25rolett kopiera36", "26rolett kopiera13",
            "27rolett kopiera27", "28rolett kopiera6", "29rolett kopiera34","30rolett kopiera17" , "31rolett kopiera25", "32rolett kopiera2" , "33rolett kopiera21", "34rolett kopiera4", "35rolett kopiera19", "36rolett kopiera15 kopiera", "37rolett kopiera32" });

        private int currframe = 0;
        private int Hjulnum;

        public Form1()
        {
            InitializeComponent();
            hjuleTimer = new Timer();
            hjuleTimer.Tick += new EventHandler(Ontimedevent);
            hjuleTimer.Interval = framespeed;


        }
        //globala taggar
        List<Bet> bets = new List<Bet>();

        Timer hjuleTimer;
        int framecaunt = 0;
        int framespeed = 1;
        int winningnum;
        int betsumma = 0;
        int winnings = 0;
        int summa = 0;
        int playnumber;
       

        string betcatch;
        string playcatch;


        //denna funktion får hjulet att snurra och gör att den saktar ner innan den stannar på det vinnnande numeret
        private void Ontimedevent(object sender, EventArgs e)
        {
            currframe = ((currframe + 1) % frames.Count);
            Bitmap bmp = (Bitmap)Properties.Resources.ResourceManager.GetObject(frames[currframe]);
            roletthjule.Image = bmp;
            framecaunt++;
            //grör varge snur olika långa så då skapas ett random tal varge gång


            if (framecaunt == 6 * 37)
            {
                framespeed = 50;
            }
            if (framecaunt == 8 * 37)
            {
                framespeed = 150;
            }
            if (framecaunt == 8 * 37 + Hjulnum)
            {

                hjuleTimer.Stop();
                framespeed = 1;
                framecaunt = 0;
                Winorloss();

                Hjulnum = 0;

                

            }
            hjuleTimer.Interval = framespeed;
        }

        //startar hjulet och får fram de vinnande numret
        private void roletthjule_Click(object sender, EventArgs e)
        {
            currframe = 0;
            hjuleTimer.Start();
            Random hjulrandom = new Random();
            Hjulnum = hjulrandom.Next(37);

            string test = frames[Hjulnum];
            string[] parts = test.Split("kopiera");
            

            winningnum = Convert.ToInt32(parts[1]);
        }


        //funtion för att beta på inviduelt tal
        private void numbutton_Click(object sender, EventArgs e)
        {
            Catch_textBoxbet_Text();

            if (sender is Button btn)
            {
                int number = Convert.ToInt32(btn.Tag);

                bets.Add(new Bet
                {
                    Numbers = new List<int> { number },
                    Amount = betsumma,
                    Multiplier = 36
                });
            }

            Totelbetlabel.Text = betsumma.ToString();
        }

        //fångar up det numer man skriver in och ser till att det är ett numer
        private void Catch_textBoxbet_Text()
        {
            if (textBoxbet.Text != "")
            {
                try
                {
                    betsumma = Convert.ToInt32(textBoxbet.Text);
                    
                }
                catch
                {
                   
                    MessageBox.Show("invalid input");
                }
                textBoxbet.Text = "";
                
               
            }
        }
        //funtion för de tre olika 12delar bets
        private void Twelv_Clicks(object sender, EventArgs e)
        {
            if (sender is Button bnt)
            {
                Catch_textBoxbet_Text();
                playcatch = (string)bnt.Tag;
                playnumber = Convert.ToInt32(playcatch);
            }
            Calkulator();
        }



        //den här funktionen lägger in de du bettar på i en class.


        private void Calkulator()
        {
            List<int> numbers = new List<int>();
            int multiplier = 2;

            if (playnumber == 2) // röd
                numbers = new List<int> { 1, 3, 5, 7, 9, 12, 14, 16, 18, 19, 21, 23, 25, 27, 30, 32, 34, 36 };

            else if (playnumber == 3) // svart
                numbers = new List<int> { 2, 4, 6, 8, 10, 11, 13, 15, 17, 20, 22, 24, 26, 28, 29, 31, 33, 35 };

            else if (playnumber == 6) // 1-18
                numbers = Enumerable.Range(1, 18).ToList();

            else if (playnumber == 7) // 19-36
                numbers = Enumerable.Range(19, 18).ToList();

            else if (playnumber == 8) // 1-12
            {
                numbers = Enumerable.Range(1, 12).ToList();
                multiplier = 3;
            }

            else if (playnumber == 9) // 13-24
            {
                numbers = Enumerable.Range(13, 12).ToList();
                multiplier = 3;
            }

            else if (playnumber == 10) // 25-36
            {
                numbers = Enumerable.Range(25, 12).ToList();
                multiplier = 3;
            }

            bets.Add(new Bet
            {
                Numbers = numbers,
                Amount = betsumma,
                Multiplier = multiplier
            });

            Totelbetlabel.Text = "Bet placed!";
        }

        //funktioner för resten av knaparna. 
        private void to18_Click(object sender, EventArgs e)
        {
            if (sender is Button bnt)
            {
                Catch_textBoxbet_Text();
                playcatch = (string)bnt.Tag;
                playnumber = Convert.ToInt32(playcatch);
            }
            Calkulator();
        }

        private void Even_Click(object sender, EventArgs e)
        {
            if (sender is Button bnt)
            {
                Catch_textBoxbet_Text();
                playcatch = (string)bnt.Tag;
                playnumber = Convert.ToInt32(playcatch);
            }
            Calkulator();
        }

        private void to36_Click(object sender, EventArgs e)
        {
            if (sender is Button bnt)
            {
                Catch_textBoxbet_Text();
                playcatch = (string)bnt.Tag;
                playnumber = Convert.ToInt32(playcatch);
            }
            Calkulator();
        }

        private void red_Click(object sender, EventArgs e)
        {
            if (sender is Button bnt)
            {
                Catch_textBoxbet_Text();
                playcatch = (string)bnt.Tag;
                playnumber = Convert.ToInt32(playcatch);
            }
            Calkulator();
        }

        private void Black_Click(object sender, EventArgs e)
        {
            if (sender is Button bnt)
            {
                Catch_textBoxbet_Text();
                playcatch = (string)bnt.Tag;
                playnumber = Convert.ToInt32(playcatch);
            }
            Calkulator();
        }
        //funktion som kollar on du van och säter in på saldo de du van eller förlora
        private void Winorloss()
        {
            foreach (var bet in bets)
            {
                if (bet.Numbers.Contains(winningnum))
                {
                    summa += bet.Amount * bet.Multiplier;
                }
                else
                {
                    summa -= bet.Amount;
                }
            }

            saldo.Text = summa.ToString();

            bets.Clear();
            betsumma = 0;
            Totelbetlabel.Text = "0";
        }


    }
    public class Bet
    {
        public List<int> Numbers { get; set; }
        public int Amount { get; set; }
        public int Multiplier { get; set; }
    }
}
