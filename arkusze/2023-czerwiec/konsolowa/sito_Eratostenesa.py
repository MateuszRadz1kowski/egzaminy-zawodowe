import math

# *******************************************************
#  nazwa funkcji: zapelnil_sito
#  parametry wejściowe: n - liczba naturalna, sito - lista wartości logicznych
#  wartość zwracana: None
#  informacje: Funkcja wypełnia listę sito wartościami True, z wyjątkiem indeksów 0 i 1, które są ustawiane na False
#  autor: 00000000
# ****************************************************
def zapelnil_sito(n, sito):
  sito[:] = [True] * n
  sito[0] = False
  sito[1] = False


n = 100
sito = []
zapelnil_sito(n, sito)


# *******************************************************
#  nazwa funkcji: sito_eratostenesa
#  parametry wejściowe: n - liczba naturalna, sito - lista wartości logicznych
#  wartość zwracana: None
#  informacje: Funkcja implementuje algorytm sita Eratostenesa
#  autor: 00000000
# ****************************************************
def sito_eratostenesa(n, sito):
  for i in range(2, int(math.sqrt(n)) + 1):
    if sito[i]:
      for j in range(i * i, n, i):
        sito[j] = False
  
sito_eratostenesa(n, sito)

for i in range(len(sito)):
  if sito[i]:
    print(i, end=" ")