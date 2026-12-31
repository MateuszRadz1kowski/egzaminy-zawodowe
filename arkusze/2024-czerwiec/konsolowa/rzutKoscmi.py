import random

liczba_rzutow = 0
while liczba_rzutow < 3 or liczba_rzutow > 10:
    liczba_rzutow = int(input("Ile kostek chcesz rzucić?(3-10)\n"))

# ************************************************
#  nazwa: rzuc_koscmi
  #  opis: <co wykonuje funkcja / metoda?>
  #  parametry: liczba_rzutow - liczba rzutów kostką
#  zwracany typ i opis: jesli użytkownik chce zagrać ponownie, funkcja wywołuje się rekurencyjnie, w przeciwnym razie kończy działanie programu
#  autor: 00000000
# ************************************************
def rzuc_koscmi(liczba_rzutow):
  wyniki = []
  for i in range(liczba_rzutow):
    rzut = random.randint(1,6)
    wyniki.append(rzut)
    print(f"Kostka {i+1}: {rzut}")
  print(f"Liczba uzyskanych punktów: {policz_punkty(wyniki)}")
  czyZnowGrac = input("Jescze raz? (t/n)\n")
  if czyZnowGrac == "t":
    return rzuc_koscmi(liczba_rzutow)
  elif czyZnowGrac == "n":
    exit
  
# ************************************************
#  nazwa: policz_punkty
#  opis: Funkcja liczy punkty za powtarzające się wartości w wynikach rzutów kostką. Dla każdej wartości, która pojawia się więcej niż raz, dodaje do sumy punktów wartość tej kostki pomnożoną przez liczbę jej wystąpień.
#  parametry: wyniki - lista wyników rzutów kostką
#  zwracany typ i opis: suma_punktow - całkowita liczba uzyskanych punktów
#  autor: 00000000
# ************************************************
def policz_punkty(wyniki):
  powtarzajace_wartosci = {}
  suma_punktow = 0
  for i in range(len(wyniki)):
    if wyniki[i] not in powtarzajace_wartosci:
      powtarzajace_wartosci[wyniki[i]] = 1
    else:
      powtarzajace_wartosci[wyniki[i]] +=1
  
  for key in powtarzajace_wartosci:
    if powtarzajace_wartosci[key] > 1:
      suma_punktow += key * powtarzajace_wartosci[key]
  return suma_punktow

print(rzuc_koscmi(liczba_rzutow))