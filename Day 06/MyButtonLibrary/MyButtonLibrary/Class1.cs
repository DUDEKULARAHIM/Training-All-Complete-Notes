namespace MyButtonLibrary;

public delegate void MyDelegate(string s);

public class MyButton
{
    public event MyDelegate Click;  // Declare an event
    public void SimulateClick(string msg)
    {
        Click(msg);     // Fire the event
    }
}
