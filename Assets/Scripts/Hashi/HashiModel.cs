using System;
using System.Collections.Generic;

namespace Puentes.Hashi
{
    public enum HashiDifficulty
    {
        Facil,
        Media,
        Dificil,
        Experto
    }

    public enum HashiGameMode
    {
        Clasico,
        Reparacion,
        Contrarreloj
    }

    [Serializable]
    public class Island
    {
        public int Id;
        public int X;
        public int Y;
        public int TargetDegree;
        public int CurrentDegree;
        public int SolutionDegree;
        public readonly List<int> EdgeIds = new List<int>();

        public bool IsComplete => CurrentDegree == TargetDegree;
        public bool IsOverfilled => CurrentDegree > TargetDegree;
        public int Remaining => TargetDegree - CurrentDegree;
    }

    [Serializable]
    public class BridgeEdge
    {
        public int Id;
        public int IslandA;
        public int IslandB;
        public bool IsHorizontal;
        public int MinX;
        public int MaxX;
        public int MinY;
        public int MaxY;
        public int Count;
        public int SolutionCount;
        public bool IsProvisional;
        public bool IsBlocked;
        public readonly List<int> CrossesEdgeIds = new List<int>();

        public bool Connects(int a, int b)
        {
            return (IslandA == a && IslandB == b) || (IslandA == b && IslandB == a);
        }

        public int Other(int islandId)
        {
            return islandId == IslandA ? IslandB : IslandA;
        }
    }

    public struct HashiSnapshot
    {
        public int[] Counts;
        public bool[] Provisional;
        public bool[] Blocked;
    }

    public struct HashiHint
    {
        public bool IsValid;
        public int EdgeId;
        public int SuggestedCount;
        public string Message;
    }

    public class HashiPuzzle
    {
        public int Width { get; }
        public int Height { get; }
        public HashiDifficulty Difficulty { get; }
        public HashiGameMode Mode { get; }
        public int Seed { get; }
        public List<Island> Islands { get; } = new List<Island>();
        public List<BridgeEdge> Edges { get; } = new List<BridgeEdge>();

        public HashiPuzzle(int width, int height, HashiDifficulty difficulty, HashiGameMode mode, int seed)
        {
            Width = width;
            Height = height;
            Difficulty = difficulty;
            Mode = mode;
            Seed = seed;
        }

        public BridgeEdge FindEdge(int islandA, int islandB)
        {
            var island = Islands[islandA];
            for (int i = 0; i < island.EdgeIds.Count; i++)
            {
                var edge = Edges[island.EdgeIds[i]];
                if (edge.Connects(islandA, islandB))
                    return edge;
            }
            return null;
        }

        public void ComputeCrossings()
        {
            for (int i = 0; i < Edges.Count; i++)
                Edges[i].CrossesEdgeIds.Clear();

            for (int i = 0; i < Edges.Count; i++)
            {
                var a = Edges[i];
                for (int j = i + 1; j < Edges.Count; j++)
                {
                    var b = Edges[j];
                    if (EdgesCross(a, b))
                    {
                        a.CrossesEdgeIds.Add(b.Id);
                        b.CrossesEdgeIds.Add(a.Id);
                    }
                }
            }
        }

        public static bool EdgesCross(BridgeEdge a, BridgeEdge b)
        {
            if (a.IsHorizontal == b.IsHorizontal)
                return false;

            var h = a.IsHorizontal ? a : b;
            var v = a.IsHorizontal ? b : a;

            return v.MinX > h.MinX && v.MinX < h.MaxX &&
                   h.MinY > v.MinY && h.MinY < v.MaxY;
        }

        public bool HasActiveCrossing(BridgeEdge edge)
        {
            for (int i = 0; i < edge.CrossesEdgeIds.Count; i++)
            {
                if (Edges[edge.CrossesEdgeIds[i]].Count > 0)
                    return true;
            }
            return false;
        }

        public bool HasAnyCrossing()
        {
            for (int i = 0; i < Edges.Count; i++)
            {
                if (Edges[i].Count > 0 && HasActiveCrossing(Edges[i]))
                    return true;
            }
            return false;
        }

        public bool SetBridgeCount(int edgeId, int newCount)
        {
            return SetBridgeState(edgeId, newCount, false);
        }

        public bool SetBridgeState(int edgeId, int newCount, bool isProvisional)
        {
            var edge = Edges[edgeId];
            if (newCount < 0) newCount = 0;
            if (newCount > 2) newCount = 2;
            bool nextProv = newCount > 0 && isProvisional;
            if (edge.Count == newCount && edge.IsProvisional == nextProv) return false;

            if (newCount > 0 && HasActiveCrossing(edge))
                return false;

            int delta = newCount - edge.Count;
            edge.Count = newCount;
            edge.IsProvisional = nextProv;
            if (newCount > 0) edge.IsBlocked = false;
            Islands[edge.IslandA].CurrentDegree += delta;
            Islands[edge.IslandB].CurrentDegree += delta;
            return true;
        }

        public bool ToggleBlocked(int edgeId)
        {
            var edge = Edges[edgeId];
            if (edge.Count > 0) return false;
            edge.IsBlocked = !edge.IsBlocked;
            return true;
        }

        public bool HasProvisionalBridges()
        {
            for (int i = 0; i < Edges.Count; i++)
            {
                if (Edges[i].Count > 0 && Edges[i].IsProvisional)
                    return true;
            }
            return false;
        }

        public int ConfirmProvisionalBridges()
        {
            int confirmed = 0;
            for (int i = 0; i < Edges.Count; i++)
            {
                if (Edges[i].IsProvisional)
                {
                    Edges[i].IsProvisional = false;
                    if (Edges[i].Count > 0) confirmed++;
                }
            }
            return confirmed;
        }

        public int ClearProvisionalBridges()
        {
            int removed = 0;
            for (int i = 0; i < Edges.Count; i++)
            {
                if (Edges[i].IsProvisional)
                {
                    if (Edges[i].Count > 0) removed++;
                    Edges[i].Count = 0;
                    Edges[i].IsProvisional = false;
                }
            }
            if (removed > 0) RecalculateDegrees();
            return removed;
        }

        public void RecalculateDegrees()
        {
            for (int i = 0; i < Islands.Count; i++)
                Islands[i].CurrentDegree = 0;

            for (int i = 0; i < Edges.Count; i++)
            {
                var e = Edges[i];
                if (e.Count > 0)
                {
                    Islands[e.IslandA].CurrentDegree += e.Count;
                    Islands[e.IslandB].CurrentDegree += e.Count;
                }
            }
        }

        public void ClearBridges()
        {
            for (int i = 0; i < Edges.Count; i++)
            {
                Edges[i].Count = 0;
                Edges[i].IsProvisional = false;
                Edges[i].IsBlocked = false;
            }
            RecalculateDegrees();
        }

        public HashiSnapshot SnapshotState()
        {
            var counts = new int[Edges.Count];
            var prov = new bool[Edges.Count];
            var blocked = new bool[Edges.Count];
            for (int i = 0; i < Edges.Count; i++)
            {
                counts[i] = Edges[i].Count;
                prov[i] = Edges[i].IsProvisional;
                blocked[i] = Edges[i].IsBlocked;
            }
            return new HashiSnapshot { Counts = counts, Provisional = prov, Blocked = blocked };
        }

        public void RestoreState(HashiSnapshot snapshot)
        {
            if (snapshot.Counts == null || snapshot.Counts.Length != Edges.Count) return;
            for (int i = 0; i < Edges.Count; i++)
            {
                Edges[i].Count = snapshot.Counts[i];
                Edges[i].IsProvisional = snapshot.Provisional != null && snapshot.Provisional[i];
                Edges[i].IsBlocked = snapshot.Blocked != null && snapshot.Blocked[i];
            }
            RecalculateDegrees();
        }

        public int GetCompletedIslandCount()
        {
            int count = 0;
            for (int i = 0; i < Islands.Count; i++)
            {
                if (Islands[i].IsComplete) count++;
            }
            return count;
        }

        public int GetConnectedComponentCount()
        {
            if (Islands.Count == 0) return 0;

            var visited = new bool[Islands.Count];
            var queue = new Queue<int>();
            int components = 0;

            for (int start = 0; start < Islands.Count; start++)
            {
                if (visited[start]) continue;
                components++;
                visited[start] = true;
                queue.Enqueue(start);

                while (queue.Count > 0)
                {
                    int cur = queue.Dequeue();
                    var island = Islands[cur];
                    for (int i = 0; i < island.EdgeIds.Count; i++)
                    {
                        var edge = Edges[island.EdgeIds[i]];
                        if (edge.Count <= 0) continue;
                        int next = edge.Other(cur);
                        if (!visited[next])
                        {
                            visited[next] = true;
                            queue.Enqueue(next);
                        }
                    }
                }
            }
            return components;
        }

        public bool IsAllDegreesExact()
        {
            for (int i = 0; i < Islands.Count; i++)
            {
                if (Islands[i].CurrentDegree != Islands[i].TargetDegree)
                    return false;
            }
            return true;
        }

        public bool IsSolved()
        {
            if (Islands.Count == 0) return false;
            if (!IsAllDegreesExact()) return false;
            if (HasAnyCrossing()) return false;
            return GetConnectedComponentCount() == 1;
        }

        public HashiHint GetHint()
        {
            // 1. Check for overfilled islands or edges that contradict the target degree.
            for (int i = 0; i < Islands.Count; i++)
            {
                var island = Islands[i];
                if (island.IsOverfilled)
                {
                    for (int j = 0; j < island.EdgeIds.Count; j++)
                    {
                        var edge = Edges[island.EdgeIds[j]];
                        if (edge.Count > edge.SolutionCount)
                        {
                            return new HashiHint
                            {
                                IsValid = true,
                                EdgeId = edge.Id,
                                SuggestedCount = edge.SolutionCount,
                                Message = $"La isla {island.TargetDegree} tiene puentes de más. Quita un puente aquí."
                            };
                        }
                    }
                }
            }

            // 2. Deterministic logical deductions on remaining capacity.
            for (int i = 0; i < Islands.Count; i++)
            {
                var island = Islands[i];
                if (island.Remaining <= 0) continue;

                int maxAdditional = 0;
                int openEdges = 0;
                var capacities = new List<(BridgeEdge edge, int cap)>();

                for (int j = 0; j < island.EdgeIds.Count; j++)
                {
                    var edge = Edges[island.EdgeIds[j]];
                    if (edge.Count >= 2) continue;
                    if (edge.Count == 0 && HasActiveCrossing(edge)) continue;

                    var other = Islands[edge.Other(island.Id)];
                    int cap = Math.Min(2 - edge.Count, other.Remaining);
                    if (cap > 0)
                    {
                        openEdges++;
                        maxAdditional += cap;
                        capacities.Add((edge, cap));
                    }
                }

                if (openEdges == 0) continue;

                // All available capacity is forced.
                if (island.Remaining == maxAdditional)
                {
                    var target = capacities[0].edge;
                    return new HashiHint
                    {
                        IsValid = true,
                        EdgeId = target.Id,
                        SuggestedCount = target.Count + capacities[0].cap,
                        Message = $"A la isla {island.TargetDegree} le faltan {island.Remaining} y solo tiene esa capacidad disponible."
                    };
                }

                // Pigeonhole: if remaining > maxAdditional - cap, at least 1 bridge is forced on that edge.
                for (int k = 0; k < capacities.Count; k++)
                {
                    var item = capacities[k];
                    int othersMax = maxAdditional - item.cap;
                    if (island.Remaining > othersMax)
                    {
                        int needed = island.Remaining - othersMax;
                        return new HashiHint
                        {
                            IsValid = true,
                            EdgeId = item.edge.Id,
                            SuggestedCount = Math.Min(2, item.edge.Count + needed),
                            Message = $"Por lógica, la isla {island.TargetDegree} necesita al menos {needed} puente(s) en esta dirección."
                        };
                    }
                }
            }

            // 3. Fallback: point to an edge that differs from the generated solution.
            for (int i = 0; i < Edges.Count; i++)
            {
                var edge = Edges[i];
                if (edge.Count < edge.SolutionCount && !HasActiveCrossing(edge))
                {
                    return new HashiHint
                    {
                        IsValid = true,
                        EdgeId = edge.Id,
                        SuggestedCount = edge.SolutionCount,
                        Message = "Prueba a añadir un puente entre estas dos islas."
                    };
                }
            }

            for (int i = 0; i < Edges.Count; i++)
            {
                var edge = Edges[i];
                if (edge.Count > edge.SolutionCount)
                {
                    return new HashiHint
                    {
                        IsValid = true,
                        EdgeId = edge.Id,
                        SuggestedCount = edge.SolutionCount,
                        Message = "Este puente sobra para completar la red correcta."
                    };
                }
            }

            return new HashiHint
            {
                IsValid = false,
                EdgeId = -1,
                SuggestedCount = 0,
                Message = "¡No quedan pistas pendientes!"
            };
        }
    }
}
