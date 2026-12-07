using System;

class MyList<T>
{
    private T[] _buffer;
    private int _size;
    private int _capacity;

    public MyList()
    {
        _size = 0;
        _capacity = 4;
        _buffer = new T[_capacity];
    }

    public MyList(int cap)
    {
        if (cap < 0)
            throw new ArgumentException("Вместимость не может быть отрицательной");

        _size = 0;
        _capacity = cap;
        _buffer = new T[_capacity];
    }

    public int Size
    {
        get { return _size; }
    }

    public int Capacity
    {
        get { return _capacity; }
        set
        {
            if (value < _size || value < 0)
                throw new ArgumentException("Вместимость не может быть меньше размера списка");

            T[] newBuffer = new T[value];

            for (int i = 0; i < _size; i++)
                newBuffer[i] = _buffer[i];

            _buffer = newBuffer;
            _capacity = value;
        }
    }

    public void Add(T el)
    {
        if (_size == _capacity)
        {
            if (_capacity == 0)
                Capacity = 1;
            else
                Capacity = _capacity * 2;
        }

        _buffer[_size] = el;
        _size++;
    }

    public void Erase(int idx)
    {
        if (idx < 0 || idx >= _size)
            throw new ArgumentOutOfRangeException(nameof(idx));

        for (int i = idx; i < _size - 1; i++)
            _buffer[i] = _buffer[i + 1];

        _size--;
        _buffer[_size] = default(T);
    }

    public T this[int index]
    {
        get
        {
            if (index < 0 || index >= _size)
                throw new IndexOutOfRangeException("Такого элемента нет");

            return _buffer[index];
        }
        set
        {
            if (index < 0 || index >= _size)
                throw new IndexOutOfRangeException("Такого элемента нет");

            _buffer[index] = value;
        }
    }
}

class Program
{
    static void Main()
    {
        MyList<int> numbers = new MyList<int>();

        numbers.Add(10);
        numbers.Add(20);
        numbers.Add(30);
        numbers.Add(40);
        numbers.Add(50);

        Console.WriteLine("Размер: " + numbers.Size);
        Console.WriteLine("Вместимость: " + numbers.Capacity);
        Console.WriteLine("Элемент с индексом 1: " + numbers[1]);

        numbers.Erase(1);

        Console.WriteLine("Список после удаления:");

        for (int i = 0; i < numbers.Size; i++)
            Console.WriteLine(numbers[i]);

        Console.WriteLine("Новый размер: " + numbers.Size);
    }
}