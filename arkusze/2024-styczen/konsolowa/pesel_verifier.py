pesel = "55030101193"
pesel = input("Wpisz numer pesel: ")

# **********************************************
# nazwa funkcji: sprawdz_plec
# opis funkcji: sprawdza plec osoby posiadajacej podany pesel
# parametry: pesel - pesel ktory sprawdza funkcja
# zwracany typ i opis: <string>K jesli plec to kobieta, <string>M jesli plec to mężczyzna
# autor: 00000000
# ***********************************************
def sprawdz_plec(pesel="90051512340 "):
  if(int(pesel[-2])%2==0):
    return "K"
  else:
    return "M"
  
# **********************************************
# nazwa funkcji: sprawdz_sume_kontrolna
# opis funkcji: funkcja sprawdza czy pesel jest poprawny poprzez mechanizm cyfry kontrolnej
# parametry: pesel - pesel ktory sprawdza funkcja
# zwracany typ i opis: <bool>True jesli cyfra kontrolna jest poprawna, <bool>False jesli cyfra kontrolna nie jest poprawna
# autor: <numer zdającego>
# ***********************************************
def sprawdz_cyfre_kontrolna(pesel="55030101193"):
  wagi = [1,3,7,9,1,3,7,9,1,3]
  S = 0
  for i in range(len(pesel)-1):
    S +=int(pesel[i]) * wagi[i]
  M = S % 10
  if M==0:
    R=0
  else:
    R=10-M
  if int(pesel[-1]) == R:
    return True
  else: 
    return False
  
if sprawdz_plec(pesel)=="K": 
  print("płeć: Kobieta")
else: 
  print("płeć: Mężczyzna")
if sprawdz_cyfre_kontrolna(pesel): 
  print("Poprawna cyfra kontrolna")
else: 
  print("Niepoprawna cyfra kontrolna")