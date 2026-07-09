using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Media;

namespace Ajedrez
{
    public partial class Form1 : Form
    {
        private Image ultimaPiezaSeleccionada;
        private string ultimaTagPiezaSeleccionada;
        private string ultimaPiezaSeleccionadaPosition;
        private string ultimaPiezaSeleccionadaColor;

        private string shift = "B";
        public Form1()
        {
            InitializeComponent();
            InicializarTablero();
            panel1.SendToBack();
        }

        private void InicializarTablero()
        {
            for (int i = 0; i < 8; i++) 
            {
                for (int j = 0;  j < 8; j++) 
                {
                    chessButton btncelda = new chessButton
                    {
                        Name = $"{i},{j}",
                        Size = new Size(70, 70),
                        Location = new Point(70 * i, 70 * j),
                        BackColor = Color.Transparent,
                        FlatStyle = FlatStyle.Flat,
                        ForeColor = Color.Transparent,
                        FlatAppearance = { BorderSize = 0, MouseOverBackColor = Color.Transparent, MouseDownBackColor = Color.FromArgb(100, 52, 152, 219) },
                        BackgroundImageLayout = ImageLayout.Stretch,
                        Tag = "vacio"
                };

                    //Blancas
                    ///Peones
                    if ( j == 6) 
                    {   btncelda.BackgroundImage = Properties.Resources.pawn_white;
                        btncelda.Tag = "peonInicio";
                        btncelda.ColorPieza = "blanco";
                    }
                    ///Torres
                    if ( i == 0 && j == 7 || i == 7 && j == 7)
                    {   btncelda.BackgroundImage = Properties.Resources.rook_white;
                        btncelda.Tag = "torre";
                        btncelda.colorPieza = "blanco";
                    }
                    ///Alfiles
                    if (i == 2 && j == 7 || i == 5 && j == 7)
                    {
                        btncelda.BackgroundImage = Properties.Resources.bishop_white;
                        btncelda.Tag = "alfil";
                        btncelda.colorPieza = "blanco";
                    }
                    ///Caballos
                    if (i == 1 && j == 7 || i == 6 && j == 7)
                    {
                        btncelda.BackgroundImage = Properties.Resources.knight_white;
                        btncelda.Tag = "caballo";
                        btncelda.colorPieza = "blanco";
                    }
                    ///Reina
                    if (i == 3 && j == 7)
                    {
                        btncelda.BackgroundImage = Properties.Resources.queen_white;
                        btncelda.Tag = "reina";
                        btncelda.colorPieza = "blanco";
                    }
                    ///Rey
                    if (i == 4 && j == 7)
                    {
                        btncelda.BackgroundImage = Properties.Resources.king_white;
                        btncelda.Tag = "rey";
                        btncelda.colorPieza = "blanco";
                    }

                    //Negras
                    ///Peones
                    if (j == 1)
                    {
                        btncelda.BackgroundImage = Properties.Resources.pawn_black;
                        btncelda.Tag = "peonInicio";
                        btncelda.colorPieza = "negro";
                    }
                    ///Torres
                    if (i == 0 && j == 0 || i == 7 && j == 0)
                    {
                        btncelda.BackgroundImage = Properties.Resources.rook_black;
                        btncelda.Tag = "torre";
                        btncelda.colorPieza = "negro";
                    }
                    ///Alfiles
                    if (i == 2 && j == 0 || i == 5 && j == 0)
                    {
                        btncelda.BackgroundImage = Properties.Resources.bishop_black;
                        btncelda.Tag = "alfil";
                        btncelda.colorPieza = "negro";
                    }
                    ///Caballos
                    if (i == 1 && j == 0 || i == 6 && j == 0)
                    {
                        btncelda.BackgroundImage = Properties.Resources.knight_black;
                        btncelda.Tag = "caballo";
                        btncelda.colorPieza = "negro";
                    }
                    ///Reina
                    if (i == 3 && j == 0)
                    {
                        btncelda.BackgroundImage = Properties.Resources.queen_black;
                        btncelda.Tag = "reina";
                        btncelda.colorPieza = "negro";
                    }
                    ///Rey
                    if (i == 4 && j == 0)
                    {
                        btncelda.BackgroundImage = Properties.Resources.king_black;
                        btncelda.Tag = "rey";
                        btncelda.colorPieza = "negro";
                    }

                    btncelda.Click += (sender, e) =>
                    {
                        //---------------------piezas como tal---------------------
                        string[] coordenadas = btncelda.Name.Split(',');
                        int x = int.Parse(coordenadas[0]);
                        int y = int.Parse(coordenadas[1]);

                        //ultima pieza seleccionada
                        if (btncelda.Tag != "vacio" && shift == "B" && btncelda.colorPieza == "blanco")
                        {
                            ultimaPiezaSeleccionada = btncelda.BackgroundImage;
                            ultimaTagPiezaSeleccionada = (string)btncelda.Tag;
                            ultimaPiezaSeleccionadaColor = btncelda.ColorPieza;
                            ultimaPiezaSeleccionadaPosition = $"{x},{y}";
                        }
                        else if (btncelda.Tag != "vacio" && shift == "N" && btncelda.colorPieza == "negro")
                        {
                            ultimaPiezaSeleccionada = btncelda.BackgroundImage;
                            ultimaTagPiezaSeleccionada = (string)btncelda.Tag;
                            ultimaPiezaSeleccionadaColor = btncelda.ColorPieza;
                            ultimaPiezaSeleccionadaPosition = $"{x},{y}";
                        }

                        //movimiento
                        if (btncelda.BackColor == Color.FromArgb(150, 76, 255, 0) && btncelda.Tag == "vacio")
                        { if (ultimaPiezaSeleccionada != null && ultimaTagPiezaSeleccionada != "vacio")
                            {
                                //modificar las propiedades del nuevo botón en caso de que sea un peon que no se ha movido
                                if (ultimaTagPiezaSeleccionada == "peonInicio")
                                {
                                    btncelda.BackgroundImage = ultimaPiezaSeleccionada;
                                    btncelda.Tag = "peon";
                                    btncelda.colorPieza = ultimaPiezaSeleccionadaColor;
                                }
                                else //modificar las propiedades del nuevo botón normalmente
                                {
                                    btncelda.BackgroundImage = ultimaPiezaSeleccionada;
                                    btncelda.Tag = ultimaTagPiezaSeleccionada;
                                    btncelda.colorPieza = ultimaPiezaSeleccionadaColor;
                                }

                                //dejar botón anterior vació
                                (panel1.Controls[ultimaPiezaSeleccionadaPosition] as Button).BackgroundImage = null;
                                (panel1.Controls[ultimaPiezaSeleccionadaPosition] as Button).Tag = "vacio";
                                (panel1.Controls[ultimaPiezaSeleccionadaPosition] as chessButton).colorPieza = null;

                                //sonido
                                SoundPlayer moverPieza = new SoundPlayer(Properties.Resources.mover_pieza);
                                moverPieza.Play();

                                limpiarColores();

                                //pasar turno
                                if (shift == "B")
                                {
                                    shift = "N";
                                    pictureBox1.BackColor = Color.Black;
                                }
                                else if (shift == "N")
                                {
                                    shift = "B";
                                    pictureBox1.BackColor = Color.White;
                                };
                            }
                        }

                        //capturar
                        if (btncelda.BackColor == Color.FromArgb(150, 255, 255, 0))
                        {
                            if (ultimaPiezaSeleccionada != null && ultimaTagPiezaSeleccionada != "vacio")
                            {
                                //modificar las propiedades del nuevo botón en caso de que sea un peon que no se ha movido
                                if (ultimaTagPiezaSeleccionada == "peonInicio")
                                {
                                    btncelda.BackgroundImage = ultimaPiezaSeleccionada;
                                    btncelda.Tag = "peon";
                                    btncelda.colorPieza = ultimaPiezaSeleccionadaColor;
                                }
                                else //modificar las propiedades del nuevo botón normalmente
                                {
                                    btncelda.BackgroundImage = ultimaPiezaSeleccionada;
                                    btncelda.Tag = ultimaTagPiezaSeleccionada;
                                    btncelda.colorPieza = ultimaPiezaSeleccionadaColor;
                                }

                                //dejar botón anterior vació
                                (panel1.Controls[ultimaPiezaSeleccionadaPosition] as Button).BackgroundImage = null;
                                (panel1.Controls[ultimaPiezaSeleccionadaPosition] as Button).Tag = "vacio";
                                (panel1.Controls[ultimaPiezaSeleccionadaPosition] as chessButton).colorPieza = null;

                                //sonido
                                SoundPlayer moverPieza = new SoundPlayer(Properties.Resources.mover_pieza);
                                moverPieza.Play();

                                limpiarColores();

                                //pasar turno
                                if (shift == "B")
                                {
                                    shift = "N";
                                    pictureBox1.BackColor = Color.Black;
                                }
                                else if (shift == "N")
                                {
                                    shift = "B";
                                    pictureBox1.BackColor = Color.White;
                                };
                            }
                        }

                        //limpiar colores
                        void limpiarColores()
                        {
                            foreach (Button btn in panel1.Controls.OfType<Button>())
                                btn.BackColor = Color.Transparent;
                        }

                        if (btncelda.Tag == "vacio")
                        { limpiarColores(); }

                        if (shift == "B")
                        {
                            //Blancas
                            ///peon-blanco-inicio
                            if (btncelda.Tag == "peonInicio" && btncelda.colorPieza == "blanco" && y != 0)
                            {
                                limpiarColores();
                                string celdaArriba = $"{x},{y - 1}";
                                Button btnArriba = panel1.Controls[celdaArriba] as Button;
                                string celdaMasArriba = $"{x},{y - 2}";
                                Button btnMasArriba = panel1.Controls[celdaMasArriba] as Button;
                                if (btnArriba.Tag != "vacio") { }
                                else
                                {
                                    (panel1.Controls[celdaArriba] as Button).BackColor = Color.FromArgb(150, 76, 255, 0);
                                    if (btnMasArriba.Tag != "vacio") { }
                                    else
                                    {
                                        (panel1.Controls[celdaMasArriba] as Button).BackColor = Color.FromArgb(150, 76, 255, 0);
                                    }
                                }

                                //capturar
                                string celdaArribaIzquierda = $"{x + 1},{y - 1}";
                                chessButton btnArribaIzquierda = panel1.Controls.ContainsKey(celdaArribaIzquierda) ? panel1.Controls[celdaArribaIzquierda] as chessButton : null;
                                string celdaArribaDerecha = $"{x - 1},{y - 1}";
                                chessButton btnArribaDerecha = panel1.Controls.ContainsKey(celdaArribaDerecha) ? panel1.Controls[celdaArribaDerecha] as chessButton : null;
                                if (btnArribaIzquierda != null && btnArribaIzquierda.colorPieza == "negro" && y != 0)
                                {
                                    (panel1.Controls[celdaArribaIzquierda] as Button).BackColor = Color.FromArgb(150, 255, 255, 0);
                                }
                                if (btnArribaDerecha != null && btnArribaDerecha.colorPieza == "negro")
                                {
                                    (panel1.Controls[celdaArribaDerecha] as Button).BackColor = Color.FromArgb(150, 255, 255, 0);
                                }
                            }
                            ///peon-blanco
                            if (btncelda.Tag == "peon" && btncelda.colorPieza == "blanco" && y != 0)
                            {
                                limpiarColores();
                                string celdaArriba = $"{x},{y - 1}";
                                Button btnArriba = panel1.Controls[celdaArriba] as Button;
                                if (btnArriba.Tag != "vacio") { }
                                else
                                    (panel1.Controls[celdaArriba] as Button).BackColor = Color.FromArgb(150, 76, 255, 0);

                                //capturar
                                string celdaArribaIzquierda = $"{x + 1},{y - 1}";
                                chessButton btnArribaIzquierda = panel1.Controls.ContainsKey(celdaArribaIzquierda) ? panel1.Controls[celdaArribaIzquierda] as chessButton : null;
                                string celdaArribaDerecha = $"{x - 1},{y - 1}";
                                chessButton btnArribaDerecha = panel1.Controls.ContainsKey(celdaArribaDerecha) ? panel1.Controls[celdaArribaDerecha] as chessButton : null;
                                if (btnArribaIzquierda != null && btnArribaIzquierda.colorPieza == "negro" && y != 0)
                                {
                                    (panel1.Controls[celdaArribaIzquierda] as Button).BackColor = Color.FromArgb(150, 255, 255, 0);
                                }
                                if (btnArribaDerecha != null && btnArribaDerecha.colorPieza == "negro")
                                {
                                    (panel1.Controls[celdaArribaDerecha] as Button).BackColor = Color.FromArgb(150, 255, 255, 0);
                                }

                            }
                            else if (btncelda.Tag == "peon" && btncelda.colorPieza == "blanco" && y == 0) { limpiarColores(); }
                            ///torre-blanca
                            if (btncelda.Tag == "torre" && btncelda.colorPieza == "blanco")
                            {
                                limpiarColores();
                                // Izquierda
                                for (int k = 1; k < 8; k++)
                                {
                                    if (x - k >= 0)
                                    {
                                        string celdaIzquierda = $"{x - k},{y}";
                                        chessButton btnIzquierda = panel1.Controls[celdaIzquierda] as chessButton;
                                        if (btnIzquierda.colorPieza == "negro")
                                        {
                                            btnIzquierda.BackColor = Color.FromArgb(150, 255, 255, 0);
                                            break;
                                        };
                                        if (btnIzquierda.Tag != "vacio") break;
                                        btnIzquierda.BackColor = Color.FromArgb(150, 76, 255, 0);
                                    }
                                }
                                // Derecha
                                for (int k = 1; k < 8; k++)
                                {
                                    if (x + k < 8)
                                    {
                                        string celdaDerecha = $"{x + k},{y}";
                                        chessButton btnDerecha = panel1.Controls[celdaDerecha] as chessButton;
                                        if (btnDerecha.colorPieza == "negro")
                                        {
                                            btnDerecha.BackColor = Color.FromArgb(150, 255, 255, 0);
                                            break;
                                        };
                                        if (btnDerecha.Tag != "vacio") break;
                                        btnDerecha.BackColor = Color.FromArgb(150, 76, 255, 0);
                                    }
                                }
                                // Arriba
                                for (int k = 1; k < 8; k++)
                                {
                                    if (y - k >= 0)
                                    {
                                        string celdaArriba = $"{x},{y - k}";
                                        chessButton btnArriba = panel1.Controls[celdaArriba] as chessButton;
                                        if (btnArriba.colorPieza == "negro")
                                        {
                                            btnArriba.BackColor = Color.FromArgb(150, 255, 255, 0);
                                            break;
                                        };
                                        if (btnArriba.Tag != "vacio") break;
                                        btnArriba.BackColor = Color.FromArgb(150, 76, 255, 0);
                                    }
                                }
                                // Abajo
                                for (int k = 1; k < 8; k++)
                                {
                                    if (y + k < 8)
                                    {
                                        string celdaAbajo = $"{x},{y + k}";
                                        chessButton btnAbajo = panel1.Controls[celdaAbajo] as chessButton;
                                        if (btnAbajo.colorPieza == "negro")
                                        {
                                            btnAbajo.BackColor = Color.FromArgb(150, 255, 255, 0);
                                            break;
                                        };
                                        if (btnAbajo.Tag != "vacio") break;
                                        btnAbajo.BackColor = Color.FromArgb(150, 76, 255, 0);
                                    }
                                }
                            }
                            ///alfil-blanco
                            if (btncelda.Tag == "alfil" && btncelda.colorPieza == "blanco")
                            {
                                limpiarColores();
                                // Diagonal superior izquierda
                                for (int k = 1; k < 8; k++)
                                {
                                    if (x - k >= 0 && y - k >= 0)
                                    {
                                        string celdaDiagonalSuperiorIzquierda = $"{x - k},{y - k}";
                                        chessButton btnDiagonalSuperiorIzquierda = panel1.Controls[celdaDiagonalSuperiorIzquierda] as chessButton;
                                        if (btnDiagonalSuperiorIzquierda.colorPieza == "negro")
                                        {
                                            btnDiagonalSuperiorIzquierda.BackColor = Color.FromArgb(150, 255, 255, 0);
                                            break;
                                        };
                                        if (btnDiagonalSuperiorIzquierda.Tag != "vacio") break;
                                        btnDiagonalSuperiorIzquierda.BackColor = Color.FromArgb(150, 76, 255, 0);
                                    }
                                }
                                // Diagonal superior derecha
                                for (int k = 1; k < 8; k++)
                                {
                                    if (x + k < 8 && y - k >= 0)
                                    {
                                        string celdaDiagonalSuperiorDerecha = $"{x + k},{y - k}";
                                        chessButton btnDiagonalSuperiorDerecha = panel1.Controls[celdaDiagonalSuperiorDerecha] as chessButton;
                                        if (btnDiagonalSuperiorDerecha.colorPieza == "negro")
                                        {
                                            btnDiagonalSuperiorDerecha.BackColor = Color.FromArgb(150, 255, 255, 0);
                                            break;
                                        };
                                        if (btnDiagonalSuperiorDerecha.Tag != "vacio") break;
                                        btnDiagonalSuperiorDerecha.BackColor = Color.FromArgb(150, 76, 255, 0);
                                    }
                                }
                                // Diagonal inferior izquierda
                                for (int k = 1; k < 8; k++)
                                {
                                    if (x - k >= 0 && y + k < 8)
                                    {
                                        string celdaDiagonalInferiorIzquierda = $"{x - k},{y + k}";
                                        chessButton btnDiagonalInferiorIzquierda = panel1.Controls[celdaDiagonalInferiorIzquierda] as chessButton;
                                        if (btnDiagonalInferiorIzquierda.colorPieza == "negro")
                                        {
                                            btnDiagonalInferiorIzquierda.BackColor = Color.FromArgb(150, 255, 255, 0);
                                            break;
                                        };
                                        if (btnDiagonalInferiorIzquierda.Tag != "vacio") break;
                                        btnDiagonalInferiorIzquierda.BackColor = Color.FromArgb(150, 76, 255, 0);
                                    }
                                }
                                // Diagonal inferior derecha
                                for (int k = 1; k < 8; k++)
                                {
                                    if (x + k < 8 && y + k < 8)
                                    {
                                        string celdaDiagonalInferiorDerecha = $"{x + k},{y + k}";
                                        chessButton btnDiagonalInferiorDerecha = panel1.Controls[celdaDiagonalInferiorDerecha] as chessButton;
                                        if (btnDiagonalInferiorDerecha.colorPieza == "negro")
                                        {
                                            btnDiagonalInferiorDerecha.BackColor = Color.FromArgb(150, 255, 255, 0);
                                            break;
                                        };
                                        if (btnDiagonalInferiorDerecha.Tag != "vacio") break;
                                        btnDiagonalInferiorDerecha.BackColor = Color.FromArgb(150, 76, 255, 0);
                                    }
                                }
                            }
                            ///caballo-blanco
                            if (btncelda.Tag == "caballo" && btncelda.colorPieza == "blanco")
                            {
                                limpiarColores();
                                int[] movimientosX = { -2, -1, 1, 2, 2, 1, -1, -2 };
                                int[] movimientosY = { 1, 2, 2, 1, -1, -2, -2, -1 };

                                for (i = 0; i < 8; i++)
                                {
                                    int nuevoX = x + movimientosX[i];
                                    int nuevoY = y + movimientosY[i];

                                    if (nuevoX >= 0 && nuevoX < 8 && nuevoY >= 0 && nuevoY < 8)
                                    {
                                        string celdaCaballo = $"{nuevoX},{nuevoY}";
                                        chessButton btnCaballo = panel1.Controls[celdaCaballo] as chessButton;
                                        if (btnCaballo.colorPieza == "negro") btnCaballo.BackColor = Color.FromArgb(150, 255, 255, 0);
                                        if (btnCaballo.Tag != "vacio") continue;
                                        btnCaballo.BackColor = Color.FromArgb(150, 76, 255, 0);
                                    }
                                }
                            }
                            ///reina-blanca
                            if (btncelda.Tag == "reina" && btncelda.colorPieza == "blanco")
                            {
                                limpiarColores();
                                // Izquierda
                                for (int k = 1; k < 8; k++)
                                {
                                    if (x - k >= 0)
                                    {
                                        string celdaIzquierda = $"{x - k},{y}";
                                        chessButton btnIzquierda = panel1.Controls[celdaIzquierda] as chessButton;
                                        if (btnIzquierda.colorPieza == "negro")
                                        {
                                            btnIzquierda.BackColor = Color.FromArgb(150, 255, 255, 0);
                                            break;
                                        };
                                        if (btnIzquierda.Tag != "vacio") break;
                                        btnIzquierda.BackColor = Color.FromArgb(150, 76, 255, 0);
                                    }
                                }
                                // Derecha
                                for (int k = 1; k < 8; k++)
                                {
                                    if (x + k < 8)
                                    {
                                        string celdaDerecha = $"{x + k},{y}";
                                        chessButton btnDerecha = panel1.Controls[celdaDerecha] as chessButton;
                                        if (btnDerecha.colorPieza == "negro")
                                        {
                                            btnDerecha.BackColor = Color.FromArgb(150, 255, 255, 0);
                                            break;
                                        };
                                        if (btnDerecha.Tag != "vacio") break;
                                        btnDerecha.BackColor = Color.FromArgb(150, 76, 255, 0);
                                    }
                                }
                                // Arriba
                                for (int k = 1; k < 8; k++)
                                {
                                    if (y - k >= 0)
                                    {
                                        string celdaArriba = $"{x},{y - k}";
                                        chessButton btnArriba = panel1.Controls[celdaArriba] as chessButton;
                                        if (btnArriba.colorPieza == "negro")
                                        {
                                            btnArriba.BackColor = Color.FromArgb(150, 255, 255, 0);
                                            break;
                                        };
                                        if (btnArriba.Tag != "vacio") break;
                                        btnArriba.BackColor = Color.FromArgb(150, 76, 255, 0);
                                    }
                                }
                                // Abajo
                                for (int k = 1; k < 8; k++)
                                {
                                    if (y + k < 8)
                                    {
                                        string celdaAbajo = $"{x},{y + k}";
                                        chessButton btnAbajo = panel1.Controls[celdaAbajo] as chessButton;
                                        if (btnAbajo.colorPieza == "negro")
                                        {
                                            btnAbajo.BackColor = Color.FromArgb(150, 255, 255, 0);
                                            break;
                                        };
                                        if (btnAbajo.Tag != "vacio") break;
                                        btnAbajo.BackColor = Color.FromArgb(150, 76, 255, 0);
                                    }
                                }
                                // Diagonal superior izquierda
                                for (int k = 1; k < 8; k++)
                                {
                                    if (x - k >= 0 && y - k >= 0)
                                    {
                                        string celdaDiagonalSuperiorIzquierda = $"{x - k},{y - k}";
                                        chessButton btnDiagonalSuperiorIzquierda = panel1.Controls[celdaDiagonalSuperiorIzquierda] as chessButton;
                                        if (btnDiagonalSuperiorIzquierda.colorPieza == "negro")
                                        {
                                            btnDiagonalSuperiorIzquierda.BackColor = Color.FromArgb(150, 255, 255, 0);
                                            break;
                                        };
                                        if (btnDiagonalSuperiorIzquierda.Tag != "vacio") break;
                                        btnDiagonalSuperiorIzquierda.BackColor = Color.FromArgb(150, 76, 255, 0);
                                    }
                                }
                                // Diagonal superior derecha
                                for (int k = 1; k < 8; k++)
                                {
                                    if (x + k < 8 && y - k >= 0)
                                    {
                                        string celdaDiagonalSuperiorDerecha = $"{x + k},{y - k}";
                                        chessButton btnDiagonalSuperiorDerecha = panel1.Controls[celdaDiagonalSuperiorDerecha] as chessButton;
                                        if (btnDiagonalSuperiorDerecha.colorPieza == "negro")
                                        {
                                            btnDiagonalSuperiorDerecha.BackColor = Color.FromArgb(150, 255, 255, 0);
                                            break;
                                        };
                                        if (btnDiagonalSuperiorDerecha.Tag != "vacio") break;
                                        btnDiagonalSuperiorDerecha.BackColor = Color.FromArgb(150, 76, 255, 0);
                                    }
                                }
                                // Diagonal inferior izquierda
                                for (int k = 1; k < 8; k++)
                                {
                                    if (x - k >= 0 && y + k < 8)
                                    {
                                        string celdaDiagonalInferiorIzquierda = $"{x - k},{y + k}";
                                        chessButton btnDiagonalInferiorIzquierda = panel1.Controls[celdaDiagonalInferiorIzquierda] as chessButton;
                                        if (btnDiagonalInferiorIzquierda.colorPieza == "negro")
                                        {
                                            btnDiagonalInferiorIzquierda.BackColor = Color.FromArgb(150, 255, 255, 0);
                                            break;
                                        };
                                        if (btnDiagonalInferiorIzquierda.Tag != "vacio") break;
                                        btnDiagonalInferiorIzquierda.BackColor = Color.FromArgb(150, 76, 255, 0);
                                    }
                                }
                                // Diagonal inferior derecha
                                for (int k = 1; k < 8; k++)
                                {
                                    if (x + k < 8 && y + k < 8)
                                    {
                                        string celdaDiagonalInferiorDerecha = $"{x + k},{y + k}";
                                        chessButton btnDiagonalInferiorDerecha = panel1.Controls[celdaDiagonalInferiorDerecha] as chessButton;
                                        if (btnDiagonalInferiorDerecha.colorPieza == "negro")
                                        {
                                            btnDiagonalInferiorDerecha.BackColor = Color.FromArgb(150, 255, 255, 0);
                                            break;
                                        };
                                        if (btnDiagonalInferiorDerecha.Tag != "vacio") break;
                                        btnDiagonalInferiorDerecha.BackColor = Color.FromArgb(150, 76, 255, 0);
                                    }
                                }
                            }
                            ///rey-blanco
                            if (btncelda.Tag == "rey" && btncelda.colorPieza == "blanco")
                            {
                                limpiarColores();
                                int[] movimientosX = { -1, 0, 1, -1, 1, -1, 0, 1 };
                                int[] movimientosY = { -1, -1, -1, 0, 0, 1, 1, 1 };

                                for (i = 0; i < 8; i++)
                                {
                                    int nuevoX = x + movimientosX[i];
                                    int nuevoY = y + movimientosY[i];

                                    if (nuevoX >= 0 && nuevoX < 8 && nuevoY >= 0 && nuevoY < 8)
                                    {
                                        string celdaRey = $"{nuevoX},{nuevoY}";
                                        chessButton btnRey = panel1.Controls[celdaRey] as chessButton;
                                        if (btnRey.colorPieza == "negro") btnRey.BackColor = Color.FromArgb(150, 255, 255, 0);
                                        if (btnRey.Tag != "vacio") continue;
                                        btnRey.BackColor = Color.FromArgb(150, 76, 255, 0);
                                    }
                                }
                            }
                        }

                        //Negras
                        if (shift == "N")
                        {
                            ///peon-negro-inicio
                            if (btncelda.Tag == "peonInicio" && btncelda.colorPieza == "negro" && y != 7)
                            {
                                limpiarColores();
                                string celdaAbajo = $"{x},{y + 1}";
                                Button btnAbajo = panel1.Controls[celdaAbajo] as Button;
                                string celdaMasAbajo = $"{x},{y + 2}";
                                Button btnMasAbajo = panel1.Controls[celdaMasAbajo] as Button;
                                if (btnAbajo.Tag != "vacio") { }
                                else
                                {
                                    (panel1.Controls[celdaAbajo] as Button).BackColor = Color.FromArgb(150, 76, 255, 0);
                                    if (btnMasAbajo.Tag != "vacio") { }
                                    else
                                    {
                                        (panel1.Controls[celdaMasAbajo] as Button).BackColor = Color.FromArgb(150, 76, 255, 0);
                                    }
                                }

                                //capturar
                                string celdaAbajoIzquierda = $"{x + 1},{y + 1}";
                                chessButton btnAbajoIzquierda = panel1.Controls.ContainsKey(celdaAbajoIzquierda) ? panel1.Controls[celdaAbajoIzquierda] as chessButton : null;
                                string celdaAbajoDerecha = $"{x - 1},{y + 1}";
                                chessButton btnAbajoDerecha = panel1.Controls.ContainsKey(celdaAbajoDerecha) ? panel1.Controls[celdaAbajoDerecha] as chessButton : null;
                                if (btnAbajoIzquierda != null && btnAbajoIzquierda.colorPieza == "blanco" && y != 0)
                                {
                                    (panel1.Controls[celdaAbajoIzquierda] as Button).BackColor = Color.FromArgb(150, 255, 255, 0);
                                }
                                if (btnAbajoDerecha != null && btnAbajoDerecha.colorPieza == "blanco")
                                {
                                    (panel1.Controls[celdaAbajoDerecha] as Button).BackColor = Color.FromArgb(150, 255, 255, 0);
                                }
                            }
                            ///peon-negro
                            if (btncelda.Tag == "peon" && btncelda.colorPieza == "negro" && y != 7)
                            {
                                limpiarColores();
                                string celdaAbajo = $"{x},{y + 1}";
                                Button btnAbajo = panel1.Controls[celdaAbajo] as Button;
                                if (btnAbajo.Tag != "vacio") { }
                                else
                                    (panel1.Controls[celdaAbajo] as Button).BackColor = Color.FromArgb(150, 76, 255, 0);

                                //capturar
                                string celdaArribaIzquierda = $"{x + 1},{y + 1}";
                                chessButton btnArribaIzquierda = panel1.Controls.ContainsKey(celdaArribaIzquierda) ? panel1.Controls[celdaArribaIzquierda] as chessButton : null;
                                string celdaArribaDerecha = $"{x - 1},{y + 1}";
                                chessButton btnArribaDerecha = panel1.Controls.ContainsKey(celdaArribaDerecha) ? panel1.Controls[celdaArribaDerecha] as chessButton : null;
                                if (btnArribaIzquierda != null && btnArribaIzquierda.colorPieza == "blanco" && y != 0)
                                {
                                    (panel1.Controls[celdaArribaIzquierda] as Button).BackColor = Color.FromArgb(150, 255, 255, 0);
                                }
                                if (btnArribaDerecha != null && btnArribaDerecha.colorPieza == "blanco")
                                {
                                    (panel1.Controls[celdaArribaDerecha] as Button).BackColor = Color.FromArgb(150, 255, 255, 0);
                                }

                            }
                            else if (btncelda.Tag == "peon" && btncelda.colorPieza == "negro" && y == 7) { limpiarColores(); }
                            ///torre-negra
                            if (btncelda.Tag == "torre" && btncelda.colorPieza == "negro")
                            {
                                limpiarColores();
                                // Izquierda
                                for (int k = 1; k < 8; k++)
                                {
                                    if (x - k >= 0)
                                    {
                                        string celdaIzquierda = $"{x - k},{y}";
                                        chessButton btnIzquierda = panel1.Controls[celdaIzquierda] as chessButton;
                                        if (btnIzquierda.colorPieza == "blanco")
                                        {
                                            btnIzquierda.BackColor = Color.FromArgb(150, 255, 255, 0);
                                            break;
                                        };
                                        if (btnIzquierda.Tag != "vacio") break;
                                        btnIzquierda.BackColor = Color.FromArgb(150, 76, 255, 0);
                                    }
                                }
                                // Derecha
                                for (int k = 1; k < 8; k++)
                                {
                                    if (x + k < 8)
                                    {
                                        string celdaDerecha = $"{x + k},{y}";
                                        chessButton btnDerecha = panel1.Controls[celdaDerecha] as chessButton;
                                        if (btnDerecha.colorPieza == "blanco")
                                        {
                                            btnDerecha.BackColor = Color.FromArgb(150, 255, 255, 0);
                                            break;
                                        };
                                        if (btnDerecha.Tag != "vacio") break;
                                        btnDerecha.BackColor = Color.FromArgb(150, 76, 255, 0);
                                    }
                                }
                                // Arriba
                                for (int k = 1; k < 8; k++)
                                {
                                    if (y - k >= 0)
                                    {
                                        string celdaArriba = $"{x},{y - k}";
                                        chessButton btnArriba = panel1.Controls[celdaArriba] as chessButton;
                                        if (btnArriba.colorPieza == "blanco")
                                        {
                                            btnArriba.BackColor = Color.FromArgb(150, 255, 255, 0);
                                            break;
                                        };
                                        if (btnArriba.Tag != "vacio") break;
                                        btnArriba.BackColor = Color.FromArgb(150, 76, 255, 0);
                                    }
                                }
                                // Abajo
                                for (int k = 1; k < 8; k++)
                                {
                                    if (y + k < 8)
                                    {
                                        string celdaAbajo = $"{x},{y + k}";
                                        chessButton btnAbajo = panel1.Controls[celdaAbajo] as chessButton;
                                        if (btnAbajo.colorPieza == "blanco")
                                        {
                                            btnAbajo.BackColor = Color.FromArgb(150, 255, 255, 0);
                                            break;
                                        };
                                        if (btnAbajo.Tag != "vacio") break;
                                        btnAbajo.BackColor = Color.FromArgb(150, 76, 255, 0);
                                    }
                                }
                            }
                            ///alfil-negro
                            if (btncelda.Tag == "alfil" && btncelda.colorPieza == "negro")
                            {
                                limpiarColores();
                                // Diagonal superior izquierda
                                for (int k = 1; k < 8; k++)
                                {
                                    if (x - k >= 0 && y - k >= 0)
                                    {
                                        string celdaDiagonalSuperiorIzquierda = $"{x - k},{y - k}";
                                        chessButton btnDiagonalSuperiorIzquierda = panel1.Controls[celdaDiagonalSuperiorIzquierda] as chessButton;
                                        if (btnDiagonalSuperiorIzquierda.colorPieza == "blanco")
                                        {
                                            btnDiagonalSuperiorIzquierda.BackColor = Color.FromArgb(150, 255, 255, 0);
                                            break;
                                        };
                                        if (btnDiagonalSuperiorIzquierda.Tag != "vacio") break;
                                        btnDiagonalSuperiorIzquierda.BackColor = Color.FromArgb(150, 76, 255, 0);
                                    }
                                }
                                // Diagonal superior derecha
                                for (int k = 1; k < 8; k++)
                                {
                                    if (x + k < 8 && y - k >= 0)
                                    {
                                        string celdaDiagonalSuperiorDerecha = $"{x + k},{y - k}";
                                        chessButton btnDiagonalSuperiorDerecha = panel1.Controls[celdaDiagonalSuperiorDerecha] as chessButton;
                                        if (btnDiagonalSuperiorDerecha.colorPieza == "blanco")
                                        {
                                            btnDiagonalSuperiorDerecha.BackColor = Color.FromArgb(150, 255, 255, 0);
                                            break;
                                        };
                                        if (btnDiagonalSuperiorDerecha.Tag != "vacio") break;
                                        btnDiagonalSuperiorDerecha.BackColor = Color.FromArgb(150, 76, 255, 0);
                                    }
                                }
                                // Diagonal inferior izquierda
                                for (int k = 1; k < 8; k++)
                                {
                                    if (x - k >= 0 && y + k < 8)
                                    {
                                        string celdaDiagonalInferiorIzquierda = $"{x - k},{y + k}";
                                        chessButton btnDiagonalInferiorIzquierda = panel1.Controls[celdaDiagonalInferiorIzquierda] as chessButton;
                                        if (btnDiagonalInferiorIzquierda.colorPieza == "blanco")
                                        {
                                            btnDiagonalInferiorIzquierda.BackColor = Color.FromArgb(150, 255, 255, 0);
                                            break;
                                        };
                                        if (btnDiagonalInferiorIzquierda.Tag != "vacio") break;
                                        btnDiagonalInferiorIzquierda.BackColor = Color.FromArgb(150, 76, 255, 0);
                                    }
                                }
                                // Diagonal inferior derecha
                                for (int k = 1; k < 8; k++)
                                {
                                    if (x + k < 8 && y + k < 8)
                                    {
                                        string celdaDiagonalInferiorDerecha = $"{x + k},{y + k}";
                                        chessButton btnDiagonalInferiorDerecha = panel1.Controls[celdaDiagonalInferiorDerecha] as chessButton;
                                        if (btnDiagonalInferiorDerecha.colorPieza == "blanco")
                                        {
                                            btnDiagonalInferiorDerecha.BackColor = Color.FromArgb(150, 255, 255, 0);
                                            break;
                                        };
                                        if (btnDiagonalInferiorDerecha.Tag != "vacio") break;
                                        btnDiagonalInferiorDerecha.BackColor = Color.FromArgb(150, 76, 255, 0);
                                    }
                                }
                            }
                            ///caballo-negro
                            if (btncelda.Tag == "caballo" && btncelda.colorPieza == "negro")
                            {
                                limpiarColores();
                                int[] movimientosX = { -2, -1, 1, 2, 2, 1, -1, -2 };
                                int[] movimientosY = { 1, 2, 2, 1, -1, -2, -2, -1 };

                                for (i = 0; i < 8; i++)
                                {
                                    int nuevoX = x + movimientosX[i];
                                    int nuevoY = y + movimientosY[i];

                                    if (nuevoX >= 0 && nuevoX < 8 && nuevoY >= 0 && nuevoY < 8)
                                    {
                                        string celdaCaballo = $"{nuevoX},{nuevoY}";
                                        chessButton btnCaballo = panel1.Controls[celdaCaballo] as chessButton;
                                        if (btnCaballo.colorPieza == "blanco") btnCaballo.BackColor = Color.FromArgb(150, 255, 255, 0);
                                        if (btnCaballo.Tag != "vacio") continue;
                                        btnCaballo.BackColor = Color.FromArgb(150, 76, 255, 0);
                                    }
                                }
                            }
                            ///reina-negra
                            if (btncelda.Tag == "reina" && btncelda.colorPieza == "negro")
                            {
                                limpiarColores();
                                // Izquierda
                                for (int k = 1; k < 8; k++)
                                {
                                    if (x - k >= 0)
                                    {
                                        string celdaIzquierda = $"{x - k},{y}";
                                        chessButton btnIzquierda = panel1.Controls[celdaIzquierda] as chessButton;
                                        if (btnIzquierda.colorPieza == "blanco")
                                        {
                                            btnIzquierda.BackColor = Color.FromArgb(150, 255, 255, 0);
                                            break;
                                        };
                                        if (btnIzquierda.Tag != "vacio") break;
                                        btnIzquierda.BackColor = Color.FromArgb(150, 76, 255, 0);
                                    }
                                }
                                // Derecha
                                for (int k = 1; k < 8; k++)
                                {
                                    if (x + k < 8)
                                    {
                                        string celdaDerecha = $"{x + k},{y}";
                                        chessButton btnDerecha = panel1.Controls[celdaDerecha] as chessButton;
                                        if (btnDerecha.colorPieza == "blanco")
                                        {
                                            btnDerecha.BackColor = Color.FromArgb(150, 255, 255, 0);
                                            break;
                                        };
                                        if (btnDerecha.Tag != "vacio") break;
                                        btnDerecha.BackColor = Color.FromArgb(150, 76, 255, 0);
                                    }
                                }
                                // Arriba
                                for (int k = 1; k < 8; k++)
                                {
                                    if (y - k >= 0)
                                    {
                                        string celdaArriba = $"{x},{y - k}";
                                        chessButton btnArriba = panel1.Controls[celdaArriba] as chessButton;
                                        if (btnArriba.colorPieza == "blanco")
                                        {
                                            btnArriba.BackColor = Color.FromArgb(150, 255, 255, 0);
                                            break;
                                        };
                                        if (btnArriba.Tag != "vacio") break;
                                        btnArriba.BackColor = Color.FromArgb(150, 76, 255, 0);
                                    }
                                }
                                // Abajo
                                for (int k = 1; k < 8; k++)
                                {
                                    if (y + k < 8)
                                    {
                                        string celdaAbajo = $"{x},{y + k}";
                                        chessButton btnAbajo = panel1.Controls[celdaAbajo] as chessButton;
                                        if (btnAbajo.colorPieza == "blanco")
                                        {
                                            btnAbajo.BackColor = Color.FromArgb(150, 255, 255, 0);
                                            break;
                                        };
                                        if (btnAbajo.Tag != "vacio") break;
                                        btnAbajo.BackColor = Color.FromArgb(150, 76, 255, 0);
                                    }
                                }
                                // Diagonal superior izquierda
                                for (int k = 1; k < 8; k++)
                                {
                                    if (x - k >= 0 && y - k >= 0)
                                    {
                                        string celdaDiagonalSuperiorIzquierda = $"{x - k},{y - k}";
                                        chessButton btnDiagonalSuperiorIzquierda = panel1.Controls[celdaDiagonalSuperiorIzquierda] as chessButton;
                                        if (btnDiagonalSuperiorIzquierda.colorPieza == "blanco")
                                        {
                                            btnDiagonalSuperiorIzquierda.BackColor = Color.FromArgb(150, 255, 255, 0);
                                            break;
                                        };
                                        if (btnDiagonalSuperiorIzquierda.Tag != "vacio") break;
                                        btnDiagonalSuperiorIzquierda.BackColor = Color.FromArgb(150, 76, 255, 0);
                                    }
                                }
                                // Diagonal superior derecha
                                for (int k = 1; k < 8; k++)
                                {
                                    if (x + k < 8 && y - k >= 0)
                                    {
                                        string celdaDiagonalSuperiorDerecha = $"{x + k},{y - k}";
                                        chessButton btnDiagonalSuperiorDerecha = panel1.Controls[celdaDiagonalSuperiorDerecha] as chessButton;
                                        if (btnDiagonalSuperiorDerecha.colorPieza == "blanco")
                                        {
                                            btnDiagonalSuperiorDerecha.BackColor = Color.FromArgb(150, 255, 255, 0);
                                            break;
                                        };
                                        if (btnDiagonalSuperiorDerecha.Tag != "vacio") break;
                                        btnDiagonalSuperiorDerecha.BackColor = Color.FromArgb(150, 76, 255, 0);
                                    }
                                }
                                // Diagonal inferior izquierda
                                for (int k = 1; k < 8; k++)
                                {
                                    if (x - k >= 0 && y + k < 8)
                                    {
                                        string celdaDiagonalInferiorIzquierda = $"{x - k},{y + k}";
                                        chessButton btnDiagonalInferiorIzquierda = panel1.Controls[celdaDiagonalInferiorIzquierda] as chessButton;
                                        if (btnDiagonalInferiorIzquierda.colorPieza == "blanco")
                                        {
                                            btnDiagonalInferiorIzquierda.BackColor = Color.FromArgb(150, 255, 255, 0);
                                            break;
                                        };
                                        if (btnDiagonalInferiorIzquierda.Tag != "vacio") break;
                                        btnDiagonalInferiorIzquierda.BackColor = Color.FromArgb(150, 76, 255, 0);
                                    }
                                }
                                // Diagonal inferior derecha
                                for (int k = 1; k < 8; k++)
                                {
                                    if (x + k < 8 && y + k < 8)
                                    {
                                        string celdaDiagonalInferiorDerecha = $"{x + k},{y + k}";
                                        chessButton btnDiagonalInferiorDerecha = panel1.Controls[celdaDiagonalInferiorDerecha] as chessButton;
                                        if (btnDiagonalInferiorDerecha.colorPieza == "blanco")
                                        {
                                            btnDiagonalInferiorDerecha.BackColor = Color.FromArgb(150, 255, 255, 0);
                                            break;
                                        };
                                        if (btnDiagonalInferiorDerecha.Tag != "vacio") break;
                                        btnDiagonalInferiorDerecha.BackColor = Color.FromArgb(150, 76, 255, 0);
                                    }
                                }
                            }
                            ///rey-negro
                            if (btncelda.Tag == "rey" && btncelda.colorPieza == "negro")
                            {
                                limpiarColores();
                                int[] movimientosX = { -1, 0, 1, -1, 1, -1, 0, 1 };
                                int[] movimientosY = { -1, -1, -1, 0, 0, 1, 1, 1 };

                                for (i = 0; i < 8; i++)
                                {
                                    int nuevoX = x + movimientosX[i];
                                    int nuevoY = y + movimientosY[i];

                                    if (nuevoX >= 0 && nuevoX < 8 && nuevoY >= 0 && nuevoY < 8)
                                    {
                                        string celdaRey = $"{nuevoX},{nuevoY}";
                                        chessButton btnRey = panel1.Controls[celdaRey] as chessButton;
                                        if (btnRey.colorPieza == "blanco") btnRey.BackColor = Color.FromArgb(150, 255, 255, 0);
                                        if (btnRey.Tag != "vacio") continue;
                                        btnRey.BackColor = Color.FromArgb(150, 76, 255, 0);
                                    }
                                }
                            }
                        }
                    };
                    panel1.Controls.Add(btncelda);
                }
            }
        }

        public class chessButton: Button
        {
            public string colorPieza;

            public string ColorPieza
            {
                get { return colorPieza; }
                set { colorPieza = value; }
            }
        }
    }
}