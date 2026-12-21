using System;

public class MyList<T>
{
    private T[] _buffer;
    private int _size;
    private int _capacity;

    public MyList() : this(4)
    {
    }

    public MyList(int cap)
    {
        if (cap < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(cap));
        }

        _buffer = new T[cap];
        _capacity = cap;
    }

    public int Size => _size;

    public int Capacity
    {
        get { return _capacity; }
        set
        {
            if (value < _size)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Ёмкость не может быть меньше размера списка.");
            }

            if (value == _capacity)
            {
                return;
            }

            T[] newBuffer = new T[value];
            for (int i = 0; i < _size; i++)
            {
                newBuffer[i] = _buffer[i];
            }

            _buffer = newBuffer;
            _capacity = value;
        }
    }

    public T this[int idx]
    {
        get
        {
            CheckIndex(idx);
            return _buffer[idx];
        }
        set
        {
            CheckIndex(idx);
            _buffer[idx] = value;
        }
    }

    public void Add(T el)
    {
        if (_size == _capacity)
        {
            if (_capacity == Array.MaxLength)
            {
                throw new InvalidOperationException("Список достиг максимальной ёмкости.");
            }

            if (_capacity == 0)
            {
                Capacity = 4;
            }
            else
            {
                Capacity = (int)Math.Min((long)_capacity * 2, Array.MaxLength);
            }
        }

        _buffer[_size] = el;
        _size++;
    }

    public void Erase(int idx)
    {
        CheckIndex(idx);

        for (int i = idx; i < _size - 1; i++)
        {
            _buffer[i] = _buffer[i + 1];
        }

        _size--;
        _buffer[_size] = default!;
    }

    private void CheckIndex(int idx)
    {
        if (idx < 0 || idx >= _size)
        {
            throw new ArgumentOutOfRangeException(nameof(idx));
        }
    }
}
