namespace RadixSort;

// Graba, para la vista de barras, qué cambió en el arreglo y en el auxiliar en cada paso del algoritmo.
public class BarRecorder<T>
{
    private readonly EqualityComparer<T> comparer = EqualityComparer<T>.Default;
    private readonly List<PendingFrame> frames = [];
    private T[] initial = [];
    private T[] shadow = [];
    private bool started;
    private bool hasAuxiliary;
    private bool auxiliaryFilled;
    private int[]? pendingMarks;

    public void Capture(T[] items, T[]? output, int activeIndex, int writtenIndex)
    {
        if (!started)
        {
            initial = (T[])items.Clone();
            shadow = (T[])items.Clone();
            started = true;
        }
        hasAuxiliary |= output is not null;

        List<PendingWrite> writes = [];
        for (int i = 0; i < items.Length; i++)
        {
            if (!comparer.Equals(items[i], shadow[i]))
            {
                shadow[i] = items[i];
                writes.Add(new PendingWrite(false, i, items[i]));
            }
        }

        // Igual que en el paso a paso: un paso sin escritura en el auxiliar termina la distribución y lo vacía.
        bool clearsAuxiliary = false;
        int auxiliaryHighlight = -1;
        if (writtenIndex >= 0 && output is not null)
        {
            writes.Add(new PendingWrite(true, writtenIndex, output[writtenIndex]));
            auxiliaryFilled = true;
            auxiliaryHighlight = writtenIndex;
        }
        else if (auxiliaryFilled)
        {
            clearsAuxiliary = true;
            auxiliaryFilled = false;
        }

        int[]? marks = pendingMarks ?? (clearsAuxiliary ? [] : null);
        pendingMarks = null;
        frames.Add(new PendingFrame(writes, clearsAuxiliary, activeIndex, auxiliaryHighlight, marks));
    }

    // sizes[d] es cuántos elementos tienen el dígito d; cada marca queda en la primera posición de una urna no vacía.
    public void MarkBuckets(int start, int[] sizes)
    {
        List<int> marks = [];
        int position = start;
        foreach (int size in sizes)
        {
            if (size > 0)
                marks.Add(position);
            position += size;
        }
        pendingMarks = [.. marks];
    }

    // La altura de cada barra es la posición que el valor ocupa al final (1 a n); los valores iguales comparten altura.
    public BarTrace Build(T[] sorted)
    {
        Dictionary<object, int> heights = [];
        for (int i = 0; i < sorted.Length; i++)
            heights.TryAdd(sorted[i]!, i + 1);

        int HeightOf(T value) => heights[value!];

        return new BarTrace
        {
            InitialHeights = initial.Select(HeightOf).ToArray(),
            HasAuxiliary = hasAuxiliary,
            Frames = frames.Select(frame => new BarFrame
            {
                Writes = frame.Writes.Select(write => new BarWrite(write.ToAuxiliary, write.Index, HeightOf(write.Value))).ToArray(),
                ClearsAuxiliary = frame.ClearsAuxiliary,
                MainHighlight = frame.MainHighlight,
                AuxiliaryHighlight = frame.AuxiliaryHighlight,
                Marks = frame.Marks
            }).ToArray()
        };
    }

    private readonly record struct PendingWrite(bool ToAuxiliary, int Index, T Value);

    private sealed record PendingFrame(List<PendingWrite> Writes, bool ClearsAuxiliary, int MainHighlight, int AuxiliaryHighlight, int[]? Marks);
}

// Reconstruye las barras cuadro por cuadro a partir de lo grabado.
public class BarPlayback
{
    private readonly BarTrace trace;

    public BarPlayback(BarTrace trace)
    {
        this.trace = trace;
        Reset();
    }

    public int[] Main { get; private set; } = [];
    public int[] Auxiliary { get; private set; } = [];
    public int[] Marks { get; private set; } = [];
    public int MainHighlight { get; private set; }
    public int AuxiliaryHighlight { get; private set; }
    public int Position { get; private set; }
    public long Accesses { get; private set; }

    public int FrameCount => trace.Frames.Count;
    public int MaxHeight => trace.InitialHeights.Length;
    public bool HasAuxiliary => trace.HasAuxiliary;
    public bool Finished => Position >= trace.Frames.Count;

    public void Reset()
    {
        Main = (int[])trace.InitialHeights.Clone();
        Auxiliary = new int[Main.Length];
        Marks = [];
        MainHighlight = -1;
        AuxiliaryHighlight = -1;
        Position = 0;
        Accesses = 0;
    }

    public void Advance(int frameCount)
    {
        for (int i = 0; i < frameCount && !Finished; i++)
        {
            BarFrame frame = trace.Frames[Position++];
            if (frame.ClearsAuxiliary)
                Array.Clear(Auxiliary);

            foreach (BarWrite write in frame.Writes)
                (write.ToAuxiliary ? Auxiliary : Main)[write.Index] = write.Height;

            if (frame.Marks is not null)
                Marks = frame.Marks;

            MainHighlight = frame.MainHighlight;
            AuxiliaryHighlight = frame.AuxiliaryHighlight;
            Accesses += frame.Writes.Length + (frame.MainHighlight >= 0 ? 1 : 0);
        }

        if (Finished)
        {
            MainHighlight = -1;
            AuxiliaryHighlight = -1;
            Marks = [];
        }
    }
}
