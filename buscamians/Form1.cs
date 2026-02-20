using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace buscamians
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private Button[,] mat;

        public int casilla = 0;
        public int t = 0;
        public int band = 10;



        


        private void Crear()
        {
            Random ale = new Random();
            int minas = 0;
            int[,] matriz = new int [mat.GetLength(0), mat.GetLength(0)] ;
            while(minas < mat.GetLength(0))
            {
                int a = ale.Next(0, mat.GetLength(0));
                int b = ale.Next(0, mat.GetLength(0)); 
                
                if (matriz[a, b] == 1)
                {
                    minas--;
                }
                else
                {
                    matriz[a, b] = 1;
                }
                minas++;
            }
            
            for (int f = 0; f < mat.GetLength(0); f++)
            {
                for (int c = 0; c < mat.GetLength(0); c++)
                {
                    mat[f, c].BackColor = Color.Black;
                    
                      
                        if (matriz[f,c] > 0)
                        {
                            mat[f, c].Text = "x";
                            mat[f, c].BackColor = Color.Black; 
                            
                        }
                    
                }
            }

        }
        private void Recorrer(int fil, int col)
        {
            int m = 0;
            if (fil >= 0 && fil < mat.GetLength(0) && col >= 0 && col < mat.GetLength(0) && mat[fil,col].BackColor == Color.Black && BackColor != Color.Red && mat[fil,col].Text != "/")
            {
                if (mat[fil, col].Text != "x" || mat[fil, col].ForeColor != Color.WhiteSmoke)
                {
                    if (col < mat.GetLength(0)-1)
                    {
                        if (mat[fil, col + 1].Text == "x" || mat[fil, col].ForeColor == Color.WhiteSmoke)
                        {
                            m++;
                        }
                    }
                    if (fil < mat.GetLength(0)-1)
                    {
                        if (mat[fil + 1, col].Text == "x" || mat[fil, col].ForeColor == Color.WhiteSmoke)
                        {
                            m++;
                        }
                    }
                    if (col > 0)
                    {
                        if (mat[fil, col - 1].Text == "x" || mat[fil, col].ForeColor == Color.WhiteSmoke)
                        {
                            m++;
                        }
                    }
                    if (fil > 0)
                    {
                        if (mat[fil - 1, col].Text == "x" || mat[fil, col].ForeColor == Color.WhiteSmoke)
                        {
                            m++;
                        }
                    }
                    if (col < mat.GetLength(0)-1 && fil < mat.GetLength(0)-1)
                    {
                        if (mat[fil + 1, col + 1].Text == "x" || mat[fil, col].ForeColor == Color.WhiteSmoke)
                        {
                            m++;
                        }
                    }
                        if (fil < mat.GetLength(0)-1 && col > 0)
                        {
                            if (mat[fil + 1, col - 1].Text == "x" || mat[fil, col].ForeColor == Color.WhiteSmoke)
                            {
                                m++;
                            }
                        }
                        if (col > 0 && fil > 0)
                        {
                            if (mat[fil - 1, col - 1].Text == "x" || mat[fil, col].ForeColor == Color.WhiteSmoke)
                            {
                                m++;
                            }
                        }
                        if (fil > 0 && col < mat.GetLength(0)-1)
                        {
                            if (mat[fil - 1, col + 1].Text == "x" || mat[fil, col].ForeColor == Color.WhiteSmoke)
                            {
                                m++;
                            }
                        }

                    if (m == 0)
                    {
                        mat[fil, col].Text = "";
                        mat[fil , col].BackColor = Color.White;
                    }
                    else
                    {

                        mat[fil, col].Text = m.ToString();
                        mat[fil , col].BackColor = Color.White;
                        mat[fil , col].ForeColor = Color.Black;
                    }
                    m = 0;
                }
                if (mat[fil, col].Text == "" || mat[fil, col].Text == "?")
                {

                    Recorrer(fil, col + 1);
                    Recorrer(fil + 1, col);
                    Recorrer(fil - 1, col);
                    Recorrer(fil , col - 1);
                    Recorrer(fil+ 1, col + 1);
                    Recorrer(fil + 1, col -1);
                    Recorrer(fil - 1, col +1);
                    Recorrer(fil-1, col - 1);






                }



            }

        }
        public void perdiste()
        {
            for (int f = 0; f < mat.GetLength(0); f++)
            {
                for (int c = 0; c < mat.GetLength(0); c++)
                {
                    if ( mat[f, c].Text == "x" || mat[f, c].ForeColor == Color.WhiteSmoke)
                    {

                        mat[f, c].Text = "x";
                        mat[f, c].ForeColor = Color.Black;
                            mat[f, c].BackColor = Color.White;
                           
                            

                    }
                }
            }

        }
       
        private void presionar(object sender, System.Windows.Forms.MouseEventArgs e)
        {

            for (int f = 0; f < mat.GetLength(0); f++)
            {
                for (int c = 0; c < mat.GetLength(0); c++)

                {



                    if (sender == mat[f, c] && mat[f, c].Text != "/")
                    {
                        if (mat[f, c].Text == "x" || mat[f, c].ForeColor == Color.WhiteSmoke)
                        {
                            mat[f, c].Text = "x";
                            mat[f, c].ForeColor = Color.Red;
                            perdiste();
                            this.label1.Visible = true;
                            BackColor = Color.Red;
                        }
                        else
                            Recorrer(f, c);

                    }

                }
            }   
            for (int f = 0; f < mat.GetLength(0); f++)
            {
                for (int c = 0; c < mat.GetLength(0); c++)

                {
                    if (mat[f, c].BackColor == Color.Black && mat[f, c].Text != "x" && mat[f, c].ForeColor != Color.WhiteSmoke)
                    {
                        casilla++;

                    }



                }
                
            }
            if (casilla == 0)
            {
                label1.Text = ":D ";
                BackColor = Color.Green;
                this.label1.Visible = true;
                perdiste();
            }
            casilla = 0;




        }
        private void banderas (object sender, System.Windows.Forms.MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && BackColor != Color.Red)
            {
               

                for (int f = 0; f < mat.GetLength(0); f++)
                {
                    for (int c = 0; c < mat.GetLength(0); c++)
                    {
                        if (sender == mat[f, c])
                        {
                            if (mat[f, c].BackColor == Color.Black)
                            {
                                if (mat[f, c].Text == "" && mat[f,c].ForeColor != Color.WhiteSmoke )
                                {
                                    mat[f, c].Text = "/";
                                    band--;
                                    label3.Text = band.ToString();
                                    mat[f, c].ForeColor = Color.White;
                                }
                                else if (mat[f, c].Text == "/" && mat[f, c].ForeColor != Color.WhiteSmoke)
                                {
                                    mat[f, c].Text = "?";
                                    
                                   
                                    band++;
                                    label3.Text = band.ToString();
                                    
                                }
                                else if(mat[f, c].Text == "?" && mat[f, c].ForeColor != Color.WhiteSmoke)
                                {
                                    mat[f, c].Text = "";

                                    label3.Text = band.ToString();
                                   
                                }
                                if (mat[f, c].Text == "x" )
                                {
                                    mat[f, c].Text = "/";
                                    band--;
                                    label3.Text = band.ToString();
                                    mat[f, c].ForeColor = Color.WhiteSmoke;

                                }
                                else if (mat[f, c].Text == "/" && mat[f, c].ForeColor == Color.WhiteSmoke)
                                {
                                    mat[f, c].Text = "?";


                                    band++;
                                    label3.Text = band.ToString();

                                }
                                else if (mat[f, c].Text == "?" && mat[f, c].ForeColor == Color.WhiteSmoke)
                                {
                                    mat[f, c].Text = "x";

                                    label3.Text = band.ToString();
                                    mat[f, c].ForeColor = Color.Black;

                                }



                            }
                        }
                      
                    }
                   
                }
            }
        }

        

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Restart();
            
        }

        

        private void timer1_Tick_1(object sender, EventArgs e)
        {
            if(BackColor != Color.Red){
                label2.Text = "tiempo: " + t.ToString();
                t = t + 1;

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

            {
                int x = 10;
                int y = 50;
                button1.Enabled = false;
                button4.Enabled = false;
                button3.Enabled = false;
                button1.Visible = false;
                button4.Visible = false;
                button3.Visible = false;


                mat = new Button[30, 30];

                for (int fil = 0; fil < mat.GetLength(0); fil++)
                {
                    for (int col = 0; col < mat.GetLength(1); col++)
                    {
                        mat[fil, col] = new Button();

                        mat[fil, col].Location = new Point(x, y);
                        mat[fil, col].Size = new Size(30, 30);
                        this.mat[fil, col].MouseClick += presionar;
                        this.mat[fil, col].MouseDown += new MouseEventHandler(banderas);

                        Controls.Add(mat[fil, col]);
                        x = x + 32;
                    }
                    y = y + 32;
                    x = 10;
                }
                Crear();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {

            {
                int x = 10;
                int y = 50;
                button1.Enabled = false;
                button4.Enabled = false;
                button3.Enabled = false;
                button1.Visible = false;
                button4.Visible = false;
                button3.Visible = false;
                mat = new Button[20, 20];

                for (int fil = 0; fil < mat.GetLength(0); fil++)
                {
                    for (int col = 0; col < mat.GetLength(1); col++)
                    {
                        mat[fil, col] = new Button();

                        mat[fil, col].Location = new Point(x, y);
                        mat[fil, col].Size = new Size(30, 30);
                        this.mat[fil, col].MouseClick += presionar;
                        this.mat[fil, col].MouseDown += new MouseEventHandler(banderas);

                        Controls.Add(mat[fil, col]);
                        x = x + 32;
                    }
                    y = y + 32;
                    x = 10;
                }
                Crear();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {

            {
                int x = 10;
                int y = 50;
                button1.Enabled = false;
                button4.Enabled = false;
                button3.Enabled = false;
                button1.Visible = false;
                button4.Visible = false;
                button3.Visible = false;
                mat = new Button[10, 10];
                

                for (int fil = 0; fil < mat.GetLength(0); fil++)
                {
                    for (int col = 0; col < mat.GetLength(1); col++)
                    {
                        mat[fil, col] = new Button();

                        mat[fil, col].Location = new Point(x, y);
                        mat[fil, col].Size = new Size(30, 30);
                        this.mat[fil, col].MouseClick += presionar;
                        this.mat[fil, col].MouseDown += new MouseEventHandler(banderas);

                        Controls.Add(mat[fil, col]);
                        x = x + 32;
                    }
                    y = y + 32;
                    x = 10;
                }
                Crear();
            }
        }
    }
}