using System.Threading;

namespace ThreadPoolDemo
{
    record JobRequest(int JobId, string Description, CountdownEvent DoneSignal);
}
