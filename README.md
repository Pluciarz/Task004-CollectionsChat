[![Review Assignment Due Date](https://classroom.github.com/assets/deadline-readme-button-22041afd0340ce965d47ae6ef1cefeee28c7c493a6346c4f15d667ab976d596c.svg)](https://classroom.github.com/a/hiarYfoX)
# Zadanie 4 - Czat grupowy z SignalR

## Opis aplikacji
Celem zadania jest stworzenie prostego czatu grupowego w czasie rzeczywistym przy użyciu ASP.NET Core i SignalR. Użytkownicy będą mogli dołączać do czatu, wysyłać wiadomości i widzieć wiadomości innych użytkowników na żywo.
![Finalny wygląd aplikacji](.github/assets/gui.png)

Na powyższym obrazku możesz zobaczyć finalny wygląd aplikacji, którą właśnie stworzysz. **Aplikacja musi umożliwiać:**
 - Wysyłanie wiadomości
 - Odbieranie wiadomości w czasie rzeczywistym
 - Logowanie zdarzeń w konsolce
 - Wyświetlać listę aktywnych użytkowników
 - Informować o dołączaniu i opuszczaniu czatu przez użytkowników

Program nie zapisuje wiadomości na stałe, więc po odświeżeniu strony historia czatu zostanie utracona. **Dlatego aplikacja musi działać w czasie rzeczywistym oraz reagować na zdarzenia z serwera.**

## Twoje zadanie
Nie musisz tworzyć aplikację od zera. Poniżej znajdziesz szkielet aplikacji z podstawową konfiguracją SignalR. Twoim zadaniem jest uzupełnienie brakujących części kodu, aby aplikacja działała zgodnie z opisem powyżej.

### Etap 0: Utworzenie kolekcji

Częścią zadania jest utworzenie dwóch kolekcji, na bazie istniejących już w rozwiązaniu interfejsów.

#### Kolejka kołowa - `CircularQueue`
Twoim zadaniem jest zaimplementowanie prostej kolejki kołowej.
Kolekcja ma przechowywać maksymalnie `Capacity` elementów.
Gdy spróbujesz dodać kolejny element ponad pojemność – nadpisujemy najstarszy.

Będziesz korzystać z gotowego interfejsu `ISmartCircularCollection<T>`, więc nazwy metod i właściwości są już ustalone – trzeba je tylko poprawnie zaimplementować.
Poniżej znajduje się przykładowe użycie:
```csharp
class Program
{
    static void Main()
    {
        // Bu for z pojemnością 3
        var buffer = new SmartCircularCollection<string>(3);

        Console.WriteLine("Dodajemy 3 elementy:");
        buffer.Add("A");
        buffer.Add("B");
        buffer.Add("C");
        Wypisz(buffer);

        Console.WriteLine("\nDodajemy 4. element — nadpisze 'A':");
        buffer.Add("D");
        Wypisz(buffer);

        Console.WriteLine("\nDodajemy 5. element — nadpisze 'B':");
        buffer.Add("E");
        Wypisz(buffer);

        Console.WriteLine("\nDostęp przez indeksator:");
        Console.WriteLine($"buffer[0] = {buffer[0]}");
        Console.WriteLine($"buffer[1] = {buffer[1]}");
        Console.WriteLine($"buffer[2] = {buffer[2]}");

        buffer.Dispose();
    }

    static void Wypisz(SmartCircularCollection<string> buffer)
    {
        int i = 0;
        foreach (var item in buffer)
        {
            Console.WriteLine($"  [{i}] {item}");
            i++;
        }
    }
}
```

Jeżeli dobrze zaimplementujesz tę kolekcję, powyższy kod powinien wygenerować następujące wyjście:
```powershell
Dodajemy 3 elementy:
  [0] A
  [1] B
  [2] C

Dodajemy 4. element — nadpisze 'A':
  [0] B
  [1] C
  [2] D

Dodajemy 5. element — nadpisze 'B':
  [0] C
  [1] D
  [2] E

Dostęp przez indeksator:
buffer[0] = C
buffer[1] = D
buffer[2] = E
```

##### Wskazówki
Na pewno będziesz potrzebować pewnych pól prywatnych do przechowywania stanu kolekcji:
```csharp
private readonly T[] _items; // tablica na elementy
private int _count;          // ile elementów jest aktualnie w kolekcji
private int _startIndex;     // indeks najstarszego elementu w tablicy

//UWAGA!
//_startIndex nie oznacza „index 0 dla użytkownika”, tylko „gdzie w tablicy leży najstarszy element”.
```

Dodatkowo, w kolekcji będą występowały właściwości tylko do odczytu:
```csharp
public int Capacity { get; } // maksymalna liczba elementów
public int Count => _count;  // aktualna liczba elementów
```

W konstruktorze:
 - Sprawdź czy `capacity` jest większe od zera – jeśli nie, rzuć `ArgumentOutOfRangeException`.
 - Utwórz tablicę `_items` o rozmiarze `capacity`.
```csharp
public SmartCircularCollection(int capacity)
{
    if (capacity <= 0)
    {
        throw new ArgumentOutOfRangeException(nameof(capacity), "Pojemność musi być dodatnia.");
    }

    Capacity = capacity;
    _items = new T[capacity];
    _count = 0;
    _startIndex = 0;
}
```

Użytkownik kolekcji, może chcieć pobrać najstarszy element lub najnowszy element:
```csharp
var item = collection[0]; // najstarszy
var last = collection[collection.Count - 1]; // najnowszy

//Dlatego index 0 to najstarszy element, a nie zawsze _items[0]
```

Sprawdzaj, czy indeks jest poprawny (znajduje się w zakresie od 0 do `Count - 1`). Jeśli nie, rzuć `ArgumentOutOfRangeException`.
```csharp
if (index < 0 || index >= _count)
{
    throw new ArgumentOutOfRangeException(nameof(index), "Indeks poza zakresem kolekcji.");
}
```

Przeliczanie indeksu użytkownika na indeks w tablicy `_items`:
```csharp
int physicalIndex = (_startIndex + index) % Capacity;
```
 - `index` to indeks użytkownika (0 do Count - 1)
 - `physicalIndex` to indeks w tablicy `_items`
 - `% Capacity` zabezpiecza nas przed wyjściem poza zakres tablicy (zawijanie).

Przykładowa implementacja indeksatora:
```csharp
public T this[int index]
{
    get
    {
        if (index < 0 || index >= _count)
        {
            throw new ArgumentOutOfRangeException(nameof(index), "Indeks poza zakresem kolekcji.");
        }

        var physicalIndex = (_startIndex + index) % Capacity;
        return _items[physicalIndex];
    }
    set
    {
        if (index < 0 || index >= _count)
        {
            throw new ArgumentOutOfRangeException(nameof(index), "Indeks poza zakresem kolekcji.");
        }

        var physicalIndex = (_startIndex + index) % Capacity;
        _items[physicalIndex] = value;
    }
}
```

Przykładowa implementacja metody `Add`:
```csharp
public void Add(T item)
{
    if (_count < Capacity)
    {
        var index = (_startIndex + _count) % Capacity;
        _items[index] = item;
        _count++;
    }

    else
    {
        var overwritten = _items[_startIndex];
        _items[_startIndex] = item;
        _startIndex = (_startIndex + 1) % Capacity;
    }
}
```

Przykładowa implementacja `Remove`:
```csharp
public bool Remove(T item)
{
    for (int i = 0; i < _count; i++)
    {
        var physicalIndex = (_startIndex + i) % Capacity;
        if (Equals(_items[physicalIndex], item))
        {
            // przesuwamy elementy aby zachować kolejność w buforze
            for (int j = i; j < _count - 1; j++)
            {
                var fromIndex = (_startIndex + j + 1) % Capacity;
                var toIndex = (_startIndex + j) % Capacity;
                _items[toIndex] = _items[fromIndex];
            }

            var removeIndex = (_startIndex + _count - 1) % Capacity;
            _items[removeIndex] = default!;
            _count--;
            return true;
        }
    }

    return false;
}
```

Przykładowa implementacja `GetEnumerator`:
```csharp
public IEnumerator<T> GetEnumerator()
{
    for (int i = 0; i < _count; i++)
    {
        var physicalIndex = (_startIndex + i) % Capacity;
        yield return _items[physicalIndex];
    }
}
```

#### Kolekcja powiązań - `SmartLinkedList`
Kolekcja ma być **prostą listą jednokierunkową**, która przechowuje elementy w kolejności, ale nie używa tablicy ani listy.
Zamiast tego każdy element wie, gdzie jest następny element.

Do implementacji tej kolekcji użyj gotowego interfejsu `ISmartLinkedCollection<T>`, więc nazwy metod i właściwości są już ustalone – trzeba je tylko poprawnie zaimplementować.

##### Przykładowe metody i klasy:

Klasa wewnętrzna `Node`:
```csharp
private class Node
{
    public T Value;
    public Node? Next;

    public Node(T value) => Value = value;
}
```

Lista powinna również zawierać pewne pola prywatne:
```csharp
private Node? _head; // <-- pierwszy element listy
private Node? _tail; // <-- ostatni element listy
private int _count; // <-- liczba elementów w liście
```

Metoda `AddLast`:
```csharp
public void AddLast(T item)
{
    var node = new Node(item);
    if (_tail is null)
    {
        _head = node;
        _tail = node;
    }
    else
    {
        _tail.Next = node;
        _tail = node;
    }

    _count++;
}
```

Metoda `AddFirst`:
```csharp
public void AddFirst(T item)
{
    var node = new Node(item)
    {
        Next = _head
    };

    _head = node;
    _tail ??= node; // <-- uprzedzam pytanie, ten operator był omawiany na zajęciach
    _count++;
}
```

Metoda `Remove`:
```csharp
public bool Remove(T item)
{
    Node? previous = null;
    var current = _head;
    while (current != null)
    {
        if (Equals(current.Value, item))
        {
            if (previous == null)
            {
                _head = current.Next;
            }

            else
            {
                previous.Next = current.Next;
            }

            if (current == _tail)
            {
                _tail = previous;
            }

            _count--;
            return true;
        }

        previous = current;
        current = current.Next;
    }

    return false;
}
```

Metody `RemoveFirst`, `Clear` i `GetEnumerator` możesz zaimplementować samodzielnie, korzystając z powyższych przykładów jako wskazówek. One są na tyle proste, że nie powinieneś mieź z nimi problemu.

#### Testy jednostkowe
W rozwiązaniu znajdziesz projekt z testami jednostkowymi `CollectionsChat.Tests`. Twoim zadaniem jest uruchomienie tych testów i upewnienie się, że wszystkie przechodzą pomyślnie po zaimplementowaniu obu kolekcji.

![Testy jednostkowe](.github/assets/tests.png)

### Etap 1: Implementacja czatu grupowego
Kolekcje, które stworzyłeś w etapie 0, będą wykorzystywane w dalszej części zadania do przechowywania wiadomości i listy aktywnych użytkowników.

**Twoim zadaniem jest uzupełnienie brakujących części kodu w pliku `CollectionsChat.Client/Services/DataProvider.cs`**. Kiedy to zrobisz, aplikacja powinna działać zgodnie z opisem na początku pliku.

Aplikacja nie będzie się uruchamiała, póki nie utworzysz odpowiednich kolekcji:
```csharp
public ISmartLinkedList<ChatMessage> Messages { get; } = new SmartLinkedList<ChatMessage>();
public ISmartLinkedList<ChatUser> ActiveUsers { get; } = new SmartLinkedList<ChatUser>();
public ISmartCircularCollection<SystemLog> Logs { get; } = new SmartCircularCollection<SystemLog>(10);
```

Pamiętaj, aby wywoływać odpowiednie zdarzenia, kiedy "coś" się wydarzy:
```csharp
public event Action? MessagesChanged; // <-- kiedy zmienią się wiadomości
public event Action? ActiveUsersChanged; // <-- kiedy zmienią się aktywni użytkownicy
public event Action? LogsChanged; // <-- kiedy dodana zostanie nowa pozycja do logów
```

Do zalogowania się, użyj loginu i hasła, który otrzymałeś, i wprowadź je w górnej części pliku `DataProvider.cs`:
```csharp
public class DataProvider
{
    //todo: Wpisz tutaj otrzymane dane logowania
    private const string USERNAME = "uczen2";
    private const string PASSWORD = "Test123!";

    //...
}
```

Powodzenia! 🙂