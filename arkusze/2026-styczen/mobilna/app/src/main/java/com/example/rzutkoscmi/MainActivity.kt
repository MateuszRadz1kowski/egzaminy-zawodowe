package com.example.rzutkoscmi

import android.os.Bundle
import android.widget.Button
import android.widget.ImageView
import android.widget.TextView
import androidx.activity.enableEdgeToEdge
import androidx.appcompat.app.AppCompatActivity
import androidx.core.view.ViewCompat
import androidx.core.view.WindowInsetsCompat
import kotlin.random.Random

class MainActivity : AppCompatActivity() {
    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        enableEdgeToEdge()
        setContentView(R.layout.activity_main)

        val button = findViewById<Button>(R.id.button)
        val sumaOczekText = findViewById<TextView>(R.id.sumaOczek)
        val image1 = findViewById<ImageView>(R.id.imageView)
        val image2 = findViewById<ImageView>(R.id.imageView2)
        val image3 = findViewById<ImageView>(R.id.imageView3)
        val image4 = findViewById<ImageView>(R.id.imageView4)
        val image5 = findViewById<ImageView>(R.id.imageView5)

        val imagesArray = arrayOf(image1,image2,image3,image4,image5)

        button.setOnClickListener {
            var sumaOczek = 0
            for (i in 0..4 ){
                var randomNumber = Random.nextInt(1,6)
                sumaOczek+=randomNumber
                print(randomNumber)
                if (randomNumber == 1){
                    imagesArray[i].setImageResource(R.drawable.kosc1)
                }
                else if(randomNumber==2){
                    imagesArray[i].setImageResource(R.drawable.kosc2)
                }
                else if(randomNumber==3){
                    imagesArray[i].setImageResource(R.drawable.kosc3)
                }
                else if(randomNumber==4){
                    imagesArray[i].setImageResource(R.drawable.kosc4)
                }
                else if(randomNumber==5){
                    imagesArray[i].setImageResource(R.drawable.kosc5)
                }
                else if(randomNumber==6){
                    imagesArray[i].setImageResource(R.drawable.kosc6)
                }
            }
            sumaOczekText.text = sumaOczek.toString()
        }

        image1.setOnClickListener {
            if (image1.alpha == 0.5.toFloat()){
                image1.alpha = 1.toFloat()
            }
            else{
                image1.alpha = 0.5.toFloat()
            }
        }

        image2.setOnClickListener {
            if (image2.alpha == 0.5.toFloat()){
                image2.alpha = 1.toFloat()
            }
            else{
                image2.alpha = 0.5.toFloat()
            }
        }

        image3.setOnClickListener {
            if (image3.alpha == 0.5.toFloat()){
                image3.alpha = 1.toFloat()
            }
            else{
                image3.alpha = 0.5.toFloat()
            }
        }

        image4.setOnClickListener {
            if (image4.alpha == 0.5.toFloat()){
                image4.alpha = 1.toFloat()
            }
            else{
                image4.alpha = 0.5.toFloat()
            }
        }

        image5.setOnClickListener {
            if (image5.alpha == 0.5.toFloat()){
                image5.alpha = 1.toFloat()
            }
            else{
                image5.alpha = 0.5.toFloat()
            }
        }
    }
}