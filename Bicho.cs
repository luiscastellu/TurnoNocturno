using System;

class Bicho
{
    public int PosicionX;
    public int PosicionY;
    public string Tipo;
    public int Vida;
    public int Puntos;

    public Bicho(string tipo, int x, int y)
    {
        Tipo = tipo;
        PosicionX = x;
        PosicionY = y;
        if (Tipo == "tanque") Vida = 3; else Vida = 1;
        if (Tipo == "lento") Puntos = 10;
        if (Tipo == "rapido") Puntos = 20;
        if (Tipo == "tanque") Puntos = 50;
    }

    public void Mover(int frameActual, Random rnd)
    {
        if (Tipo == "lento") { if (frameActual % 6 == 0) PosicionY++; }
        if (Tipo == "rapido")
        {
            if (frameActual % 3 == 0)
            {
                PosicionY++;
                PosicionX += rnd.Next(-1, 2);
                if (PosicionX < 1) PosicionX = 1;
                if (PosicionX > 38) PosicionX = 38;
            }
        }
        if (Tipo == "tanque") { if (frameActual % 9 == 0) PosicionY++; }
    }

    public void RecibirDanio() { Vida--; }

    public bool EstaMuerto() { return Vida <= 0; }

    public bool TocaJugador(int jx, int jy) { return PosicionX == jx && PosicionY == jy; }

    public bool LlegaAlFondo() { return PosicionY >= 19; }

    public string Simbolo()
    {
        if (Tipo == "lento") return "b";
        if (Tipo == "rapido") return "B";
        return "M";
    }
}
