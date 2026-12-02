using System.Text;
using System.Timers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace FlappyB
{
    public class Akadaly
    {
        public Rectangle Felso { get; set; }
        public Rectangle Also { get; set; }
        public bool Pontozva { get; set; }

        public Akadaly(Rectangle felso, Rectangle also)
        {
            Felso = felso;
            Also = also;
            Pontozva = false;
        }
    }

    public partial class MainWindow : Window
    {
        private DispatcherTimer timer;

        double sebesseg = 0;
        double gravitacio = 0.5;
        double akadalySebesseg = 5;

        int currentScore = 0;

        List<Akadaly> akadalyok = new List<Akadaly>();

        Random random = new Random();

        List<Rectangle> esocseppek = new List<Rectangle>();
        bool esoAktiv = false;
        Rectangle kodReteg;
        Rectangle kodReteg2;
        Rectangle kodReteg3;
        Rectangle kodReteg4;
        Rectangle kodReteg5;
        Rectangle kodReteg6;
        bool kodAktiv = false;
        int kodIdo = 0;

        public MainWindow(string jatekMod = "alap")
        {
            InitializeComponent();

            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromMilliseconds(20);
            timer.Tick += Timer_Tick;

            point.Text = "Pontszám: 0";

            PreviewKeyDown += MainWindow_KeyDown;

            Loaded += (s, e) =>
            {
                AkadalyokLetrehozasa();

                if (jatekMod == "eso")
                {
                    EsőStart();
                }
                else if (jatekMod == "kod")
                {
                    KodStart();
                }
                else if (jatekMod == "kodeso")
                {
                    EsőKodStart();
                }
            };
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            AkadalyokLetrehozasa();

            gameStart();
        }

        private void AkadalyokLetrehozasa()
        {
            for (int i = 0; i < 11; i++)
            {
                Rectangle felso = new Rectangle();
                Rectangle also = new Rectangle();

                felso.Width = 52;
                also.Width = 52;

                ImageBrush akadalyKep = new ImageBrush();

                akadalyKep.ImageSource = new BitmapImage(
                    new Uri("pack://application:,,,/Kepek/akadaly.jpg")
                );

                akadalyKep.Stretch = Stretch.Fill;

                felso.Fill = akadalyKep;
                also.Fill = akadalyKep;

                double x = palya.ActualWidth + i * 260;

                double res = 120;
                double felsoMagassag = random.Next(50, 140);

                felso.Height = felsoMagassag;

                double alsoTop = felsoMagassag + res;

                also.Height = palya.ActualHeight - alsoTop;

                Canvas.SetLeft(felso, x);
                Canvas.SetTop(felso, 0);

                Canvas.SetLeft(also, x);
                Canvas.SetTop(also, alsoTop);

                palya.Children.Add(felso);
                palya.Children.Add(also);

                akadalyok.Add(new Akadaly(felso, also));
            }
        }

        private void MainWindow_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space && timer.IsEnabled)
            {
                if (esoAktiv)
                {
                    sebesseg = -3.5;
                }
                else
                {
                    sebesseg = -5;
                }

                e.Handled = true;
            }
        }

        private void Movement()
        {
            double aktualispozicio = Canvas.GetTop(bt);

            sebesseg += gravitacio;

            double ujpozicio = aktualispozicio + sebesseg;

            Canvas.SetTop(bt, ujpozicio);
        }

        private void AkadalyMovement()
        {
            foreach (Akadaly akadaly in akadalyok)
            {
                double x = Canvas.GetLeft(akadaly.Felso);

                x -= akadalySebesseg;

                if (x + akadaly.Felso.Width < 0)
                {
                    x = palya.ActualWidth + 100;

                    double felsoMagassag = random.Next(50, 140);
                    double res = 120;

                    akadaly.Felso.Height = felsoMagassag;

                    double alsoTop = felsoMagassag + res;

                    akadaly.Also.Height = palya.ActualHeight - alsoTop;

                    Canvas.SetTop(akadaly.Also, alsoTop);

                    akadaly.Pontozva = false;
                }

                if (!akadaly.Pontozva &&
                    x + akadaly.Felso.Width <= Canvas.GetLeft(bt))
                {
                    currentScore++;

                    point.Text = $"Pontszám: {currentScore}";

                    akadaly.Pontozva = true;
                }

                Canvas.SetLeft(akadaly.Felso, x);
                Canvas.SetLeft(akadaly.Also, x);
            }
        }
        private void EsoLetrehozasa()
        {
            esocseppek.Clear();

            for (int i = 0; i < 50; i++)
            {
                Rectangle csepp = new Rectangle();

                csepp.Width = 3;
                csepp.Height = 12;
                csepp.Fill = Brushes.LightBlue;
                csepp.Opacity = 0.7;

                double x = random.Next(0, (int)palya.ActualWidth);
                double y = random.Next(0, (int)palya.ActualHeight);

                Canvas.SetLeft(csepp, x);
                Canvas.SetTop(csepp, y);

                palya.Children.Add(csepp);

                esocseppek.Add(csepp);
            }
        }

        private void EsoMovement()
        {
            foreach (Rectangle csepp in esocseppek)
            {
                double y = Canvas.GetTop(csepp);

                y += 6;

                if (y > palya.ActualHeight)
                {
                    y = random.Next(-50, -10);

                    double x = random.Next(
                        0,
                        (int)palya.ActualWidth
                    );

                    Canvas.SetLeft(csepp, x);
                }

                Canvas.SetTop(csepp, y);
            }
        }



        private void KodLetrehozasa()
        {
            kodReteg = new Rectangle();

            kodReteg.Width = palya.ActualWidth;
            kodReteg.Height = palya.ActualHeight;

            kodReteg.Fill = Brushes.DarkGray;
            kodReteg.Opacity = 1;

            Canvas.SetLeft(kodReteg, 300);
            Canvas.SetTop(kodReteg, 0);

            kodReteg2 = new Rectangle();

            kodReteg2.Width = palya.ActualWidth;
            kodReteg2.Height = palya.ActualHeight;

            kodReteg2.Fill = Brushes.LightGray;
            kodReteg2.Opacity = 0.9;

            Canvas.SetLeft(kodReteg2, 275);
            Canvas.SetTop(kodReteg2, 0);

            kodReteg3 = new Rectangle();

            kodReteg3.Width = palya.ActualWidth;
            kodReteg3.Height = palya.ActualHeight;

            kodReteg3.Fill = Brushes.LightGray;
            kodReteg3.Opacity = 0.8;

            Canvas.SetLeft(kodReteg3, 250);
            Canvas.SetTop(kodReteg3, 0);

            kodReteg4 = new Rectangle();

            kodReteg4.Width = palya.ActualWidth;
            kodReteg4.Height = palya.ActualHeight;

            kodReteg4.Fill = Brushes.LightGray;
            kodReteg4.Opacity = 0.7;

            Canvas.SetLeft(kodReteg4, 225);
            Canvas.SetTop(kodReteg4, 0);

            kodReteg5 = new Rectangle();

            kodReteg5.Width = palya.ActualWidth;
            kodReteg5.Height = palya.ActualHeight;

            kodReteg5.Fill = Brushes.LightGray;
            kodReteg5.Opacity = 0.6;

            Canvas.SetLeft(kodReteg5, 200);
            Canvas.SetTop(kodReteg5, 0);

            kodReteg6 = new Rectangle();

            kodReteg6.Width = palya.ActualWidth;
            kodReteg6.Height = palya.ActualHeight;

            kodReteg6.Fill = Brushes.LightGray;
            kodReteg6.Opacity = 0.5;

            Canvas.SetLeft(kodReteg6, 175);
            Canvas.SetTop(kodReteg6, 0);

            palya.Children.Add(kodReteg);
            palya.Children.Add(kodReteg2);
            palya.Children.Add(kodReteg3);
            palya.Children.Add(kodReteg4);
            palya.Children.Add(kodReteg5);
            palya.Children.Add(kodReteg6);
        }


        private void UtkozesVizsgalat()
        {
            double x = Canvas.GetLeft(bt);
            double y = Canvas.GetTop(bt);

            Rect panda = new Rect(
                x,
                y,
                bt.ActualWidth,
                bt.ActualHeight
            );

            if (y <= 0 ||
                y + bt.ActualHeight >= palya.ActualHeight)
            {
                JatekVege();
                return;
            }

            foreach (Akadaly akadaly in akadalyok)
            {
                Rect felso = new Rect(
                    Canvas.GetLeft(akadaly.Felso),
                    Canvas.GetTop(akadaly.Felso),
                    akadaly.Felso.Width,
                    akadaly.Felso.Height
                );

                Rect also = new Rect(
                    Canvas.GetLeft(akadaly.Also),
                    Canvas.GetTop(akadaly.Also),
                    akadaly.Also.Width,
                    akadaly.Also.Height
                );

                if (panda.IntersectsWith(felso) ||
                    panda.IntersectsWith(also))
                {
                    JatekVege();
                    return;
                }
            }
        }

        private void JatekVege()
        {
            timer.Stop();

            MessageBox.Show($"Vesztettél! Elért Pontszám: {currentScore}");
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            Movement();

            AkadalyMovement();

            if (esoAktiv)
            {
                EsoMovement();
            }

            UtkozesVizsgalat();
        }

        private void JatekAlaphelyzet()
        {
            timer.Stop();

            currentScore = 0;

            point.Text = "Pontszám: 0";

            Canvas.SetLeft(bt, 40);
            Canvas.SetTop(bt, 100);

            sebesseg = 0;


            foreach (Rectangle csepp in esocseppek)
            {
                palya.Children.Remove(csepp);
            }

            esocseppek.Clear();

            palya.Children.Remove(kodReteg);
            palya.Children.Remove(kodReteg2);
            palya.Children.Remove(kodReteg3);
            palya.Children.Remove(kodReteg4);
            palya.Children.Remove(kodReteg5);
            palya.Children.Remove(kodReteg6);



            for (int i = 0; i < akadalyok.Count; i++)
            {
                double x = palya.ActualWidth + i * 260;

                double felsoMagassag = random.Next(50, 140);
                double res = 120;

                akadalyok[i].Felso.Height = felsoMagassag;

                double alsoTop = felsoMagassag + res;

                akadalyok[i].Also.Height =
                    palya.ActualHeight - alsoTop;

                Canvas.SetLeft(akadalyok[i].Felso, x);
                Canvas.SetTop(akadalyok[i].Felso, 0);

                Canvas.SetLeft(akadalyok[i].Also, x);
                Canvas.SetTop(akadalyok[i].Also, alsoTop);

                akadalyok[i].Pontozva = false;
            }
        }

        private void gameStart()
        {
            JatekAlaphelyzet();

            timer.Start();

            this.Focus();

            if (currentScore == 100)
            {

            }
        }

        private void EsőStart()
        {
            JatekAlaphelyzet();

            esoAktiv = true;

            EsoLetrehozasa();

            timer.Start();

            this.Focus();
        }

        private void KodStart()
        {
            JatekAlaphelyzet();

            KodLetrehozasa();

            timer.Start();

            this.Focus();


        }

        private void EsőKodStart()
        {
            JatekAlaphelyzet();

            esoAktiv = true;

            EsoLetrehozasa();

            KodLetrehozasa();

            timer.Start();

            this.Focus();
        }
         
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            gameStart();
        }
        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            EsőStart();
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            KodStart();
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            EsőKodStart();
        }
    }
}