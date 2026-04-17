using System;
using System.Collections.Generic;
using System.Text;

namespace StacksAndQueues.Backend;

public interface IQueue<T>
{
    T Dequeue();

    void Enqueue(T item);
}