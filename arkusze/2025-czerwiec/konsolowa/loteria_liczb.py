import random

__ilosc_losowan = int(input("Ile wygenerować losowań?\n"))

# **********************************************
# nazwa funkcji: wylosuj_liczby
# opis funkcji: Generuje zestawy wylosowanych liczb
# parametry: ilosc_losowan - liczba losowań do wygenerowania
# zwracany typ i opis: lista zestawów wylosowanych liczb
# autor: 00000000
# ***********************************************
def wylosuj_liczby(ilosc_losowan=__ilosc_losowan):
    __wylosowane_liczby = []
    for _ in range(ilosc_losowan):
      zestaw_liczb = []
      for _ in range(6):
        wylosowana_liczba = random.randint(1, 49)
        while wylosowana_liczba in zestaw_liczb:
            wylosowana_liczba = random.randint(1, 49)
        zestaw_liczb.append(wylosowana_liczba)
      __wylosowane_liczby.append(zestaw_liczb)
    return __wylosowane_liczby

# **********************************************
# nazwa funkcji: wyswietl_losowania
# opis funkcji: Wyświetla wylosowane liczby
# parametry: losowania - lista zestawów wylosowanych liczb
# zwracany typ i opis: brak
# autor: 00000000
# ***********************************************
def wyswietl_losowania(losowania):
  print("Zestawy wylosowanych liczb: ")
  for i in range(len(losowania)):
    print(f"Losowanie {i+1}: {' '.join(map(str, losowania[i]))}")
    
# **********************************************
# nazwa funkcji: wyswietl_wystapienia_liczb
# opis funkcji: Wyświetla liczbę wystąpień każdej liczby
# parametry: losowania - lista zestawów wylosowanych liczb
# zwracany typ i opis: brak
# autor: 00000000
# ***********************************************
def wyswietl_wystapienia_liczb(losowania):
  wystapienia = {}
  for i in range(1, 50):
    wystapienia[i] = 0
  for zestaw in losowania:
    for liczba in zestaw:
      wystapienia[liczba] += 1
      
  for liczba, ilosc in wystapienia.items():
    print(f"Wystąpienia liczby {liczba}: {ilosc}")


wyniki = wylosuj_liczby(__ilosc_losowan)
wyswietl_losowania(wyniki)
wyswietl_wystapienia_liczb(wyniki)
