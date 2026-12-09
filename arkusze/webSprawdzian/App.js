import logo from "./logo.svg";
import "./App.css";
import { Button, Form } from "react-bootstrap";
import { useState } from "react";

function App() {
  const [title, setTitle] = useState("");
  const [selectedType, setSelectedType] = useState(0);

  // *****************************************************
  //  nazwa funkcji: handleSubmit
  //  pola: brak
  //  informacje: funkcja wypisuje w konsoli aktualnie wybrany tytul i aktualnie wybrany rodzaj
  //  autor: 00000000
  // *****************************************************

  const handleSubmit = () => {
    console.log(`tytul: ${title}, rodzaj: ${selectedType}`);
  };

  return (
    // <body className="p-[20px]">
    <div className="p-[20px]" id="body">
      <Form id="form" className="p-[20px]">
        <Form.Label id="titleLabel" htmlFor="title" className="w-10">
          Tytuł filmu
        </Form.Label>
        <Form.Control
          id="title"
          type="text"
          onChange={(e) => {
            setTitle(e.target.value);
          }}
          className="w-10"
        />

        <Form.Label id="selectedTypeLabel" htmlFor="type" className="w-10">
          Rodzaj
        </Form.Label>
        <Form.Select
          id="type"
          value={selectedType}
          onChange={(e) => setSelectedType(e.target.value)}
          className="w-10"
        >
          <option value="0"></option>
          <option value="1">Komedia</option>
          <option value="2">Obyczajowy</option>
          <option value="3">Sensacyjny</option>
          <option value="4">Horror</option>
        </Form.Select>

        <Button id="submit" type="button" onClick={() => handleSubmit()}>
          Dodaj
        </Button>
      </Form>
    </div>
    // </body>
  );
}

export default App;
