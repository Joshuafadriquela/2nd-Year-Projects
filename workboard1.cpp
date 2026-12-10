//JOSHUA FADRIQUELA
#include <iostream>
#define MAX 10
using namespace std;
char que[MAX];
int front = -1;
int rear = -1;

// used to check if the queue is empty
bool isEmpty() {
    return (front == -1 && rear == -1);
}

// used to check if the queue is full
bool isFull() {
    return rear == MAX - 1;
}

// the Enqueue() function adds a value to the rear of the queue
void Enqueue(char data) {
    if (isFull()) {
        cout << "FULL QUEUE!" << endl;
    }
    else if (isEmpty()) {
        // First time use Enqueue
        rear = 0;
        front = 0;
        que[rear] = data;
        cout << "Enqueued! " << data << endl;
    }
    else {
        // Normal Enqueue
        rear++;
        que[rear] = data;
        cout << "Enqueued! " << data << endl;
    }
}

// the Dequeue() function removes a value from the front of the queue
void Dequeue() {
    if (isEmpty()) {
        cout << "Empty Queue!" << endl;
    }
    else if (front == rear) {
        // Last element in Queue
        cout << "Dequeued! " << que[front] << endl;
        que[front] = '\0';
        front = -1;
        rear = -1;
    }
    else {
        // Normal Dequeue
        cout << "Dequeued! " << que[front] << endl;
        que[front] = '\0';
        front++;
    }
}

// the peek() function returns the value at the front of the queue without removing it tldr it shows the first element in the queue
char peek() {
    if (isEmpty()) {
        cout << "Empty Queue" << endl;
        return '\0';
    }
    else {
        return que[front];
    }
}

// the size() function returns the number of elements in the queue
int size() {
    if (isEmpty()) {
        return 0;
    }
    return rear - front + 1;
}

// the Display() function displays all elements in the queue
void Display() {
    if (isEmpty()) {
        cout << "Empty Queue!" << endl;
    }
    else {
        cout << "Queue: ";
        for (int i = front; i <= rear; i++) {
            cout << que[i] << " ";
        }
        cout << endl;
    }
}

int main() {
    Enqueue('A');
    Enqueue('B');
    Enqueue('C');
    Enqueue('D');
    Enqueue('E');

    Display();

    Dequeue();
    Dequeue();

    Display();

    cout << "Front Element: " << peek() << endl;
    cout << "Queue Size: " << size() << endl;

    return 0;
}
