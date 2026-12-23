# **********************************************
# nazwa funkcji: validate_input
# opis funkcji: funkcja pobiera a i b od użytkownika i sprawdza czy są liczbami naturalnymi większymi od zera
# parametry: brak
# zwracany typ i opis: int a i int b - dwie liczby naturalne większe od zera
# autor: 00000000
# ***********************************************
def validate_input():
  a = input("Podaj pierwszą liczbę: ")
  b = input("Podaj drugą liczbę: ")
  if a.isdigit() and b.isdigit() and int(a) > 0 and int(b) > 0:
      a = int(a)
      b = int(b)
      return a,b
  else:
      print("Niepoprawne dane wejściowe. Podaj dwie liczby naturalne większe od zera.")
      return validate_input()

# **********************************************
# nazwa funkcji: euclidean_algorithm
# opis funkcji: funkcja implementuje algorytm Euklidesa do obliczania największego wspólnego dzielnika (NWD) dwóch liczb naturalnych a i b
# parametry: int a – pierwsza liczba naturalna
#  int b – druga liczba naturalna
# zwracany typ i opis: int – największy wspólny dzielnik liczb a i b
# autor: 00000000
# ***********************************************
def euclidean_algorithm(a,b):
  while a!=b:
    if a>b:
      a=a-b
    else:
      b=b-a
  return a

a,b = validate_input()
result = euclidean_algorithm(a,b)
print(f"NWD({a}, {b}) = {result}")

# **********************************************
# nazwa funkcji: test_results
# opis funkcji: funkcja testuje poprawność działania algorytmu Euklidesa
# parametry: brak
# zwracany typ i opis: brak
# autor: 00000000
# ***********************************************
def test_results():
  assert euclidean_algorithm(48, 18) == 6
  assert euclidean_algorithm(56, 98) == 14
  assert euclidean_algorithm(101, 10) == 1
  assert euclidean_algorithm(270, 192) == 6
  assert euclidean_algorithm(81, 27) == 27
  print("Wszystkie testy zakończone sukcesem")
  
test_results()