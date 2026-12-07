CircularBuffer<int> test = new CircularBuffer<int>(5);
test.Write(10);
test.Write(20);
test.Write(30);

string testToString = test.ToString();

Console.WriteLine(testToString);