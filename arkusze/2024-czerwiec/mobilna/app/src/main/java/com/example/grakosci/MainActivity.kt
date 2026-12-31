package com.example.grakosci

import android.os.Bundle
import android.widget.Button
import android.widget.ImageView
import android.widget.TextView
import androidx.activity.enableEdgeToEdge
import androidx.appcompat.app.AppCompatActivity
import kotlin.random.Random

class MainActivity : AppCompatActivity() {
    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        enableEdgeToEdge()
        setContentView(R.layout.activity_main)

        val rzucKoscmi = findViewById<Button>(R.id.rzucKoscmi)
        val resetuj = findViewById<Button>(R.id.resetuj)
        val wynikLosowania = findViewById<TextView>(R.id.wynikLosowania)
        val wynikGry = findViewById<TextView>(R.id.wynikGry)
        val listaImageView = listOf<ImageView>(
            findViewById(R.id.imageView),
            findViewById(R.id.imageView2),
            findViewById(R.id.imageView3),
            findViewById(R.id.imageView4),
            findViewById(R.id.imageView5)
        )
        val listaObrazow = listOf(
            R.drawable.kosc1,
            R.drawable.kosc2,
            R.drawable.kosc3,
            R.drawable.kosc4,
            R.drawable.kosc5,
            R.drawable.kosc6
        )

        var calkowityWynikGry = 0

        rzucKoscmi.setOnClickListener {
            val iloscWylosowanychOczek = mutableMapOf(1 to 0, 2 to 0, 3 to 0, 4 to 0, 5 to 0, 6 to 0)

            for (i in listaImageView.indices) {
                val wylosowaneOczko = Random.nextInt(1, 7)
                listaImageView[i].setImageResource(listaObrazow[wylosowaneOczko - 1])
                iloscWylosowanychOczek[wylosowaneOczko] = iloscWylosowanychOczek.getValue(wylosowaneOczko) + 1
            }

            var wynikRzutu = 0
            for ((oczka, ilosc) in iloscWylosowanychOczek) {
                if (ilosc > 1) {
                    wynikRzutu += oczka * ilosc
                }
            }

            calkowityWynikGry += wynikRzutu
            wynikLosowania.text = "Wynik tego losowania: $wynikRzutu"
            wynikGry.text = "Wynik gry: $calkowityWynikGry"
        }

        resetuj.setOnClickListener {
            for (imageView in listaImageView) {
                imageView.setImageResource(R.drawable.kosc0)
            }

            calkowityWynikGry = 0
            wynikLosowania.text = "Wynik tego losowania: 0"
            wynikGry.text = "Wynik gry: 0"
        }
    }
}