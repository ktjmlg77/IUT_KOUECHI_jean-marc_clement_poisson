using System.Collections.Concurrent;

public class Robot
{
    public string receivedText = "";
    public float distanceTelemetreDroit;
    public float distanceTelemetreCentre;
    public float distanceTelemetreGauche;

    // ConcurrentQueue : remplie par le thread de reception serie, videe par le thread UI.
    // Une Queue<byte> classique n'est pas thread-safe -> "Collection was modified" -> crash.
    public ConcurrentQueue<byte> byteListReceived = new ConcurrentQueue<byte>();
}
