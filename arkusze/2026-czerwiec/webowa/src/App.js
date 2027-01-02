import { useState } from "react";
import "./App.css";
import { Button, Card, Form } from "react-bootstrap";

function App() {
	const [adres, setAdres] = useState("");
	const [login, setLogin] = useState("");
	const [haslo, setHaslo] = useState("automatycznie generowane");
	const [isHasloChecked, setIsHasloChecked] = useState(true);
	const [zatwierdzoneDane, setZatwierdzoneDane] = useState([
		"",
		"",
		"automatycznie generowane",
	]);

	const handleChanges = (stan, wartosc) => {
		if (stan == "adres") {
			setAdres(wartosc);
		} else if (stan == "login") {
			setLogin(wartosc);
		} else if (stan == "haslo") {
			setHaslo(wartosc);
		} else if (stan == "check") {
			setIsHasloChecked(!isHasloChecked);
			setHaslo("automatycznie wygenerowane");
		} else {
			setZatwierdzoneDane([adres, login, haslo]);
		}
	};

	return (
		<div className="App App">
			<Card>
				<h1>Menadżer haseł - wykonał: 00000000</h1>
				<Form>
					<Form.Label htmlFor="adres">Adres WWW: </Form.Label>
					<Form.Control
						id="adres"
						type="text"
						placeholder="Adres strony WWW"
						onChange={(e) => handleChanges("adres", e.target.value)}
					/>

					<Form.Label htmlFor="login">Login: </Form.Label>
					<Form.Control
						id="login"
						type="text"
						placeholder="Twój login"
						onChange={(e) => handleChanges("login", e.target.value)}
					/>

					<Form.Label htmlFor="check">Wygeneruj hasło</Form.Label>
					<Form.Check
						id="check"
						checked={isHasloChecked}
						onChange={(e) => handleChanges("check", NaN)}
					></Form.Check>

					<Form.Label htmlFor="haslo">Hasło: </Form.Label>
					<Form.Control
						id="haslo"
						type="password"
						disabled={isHasloChecked}
						onChange={(e) => handleChanges("haslo", e.target.value)}
					></Form.Control>
				</Form>

				<Button onClick={handleChanges}>Zapisz</Button>
			</Card>

			<Card>
				<p className="text-primary m-2">Adres: {zatwierdzoneDane[0]}</p>
				<p className="m-2">Login: {zatwierdzoneDane[1]}</p>
				<p className="m-2">Haslo {zatwierdzoneDane[2]}</p>
			</Card>
		</div>
	);
}

export default App;
