using System;
using System.Collections.Generic;

namespace Puentes.Hashi
{
    public static class HashiGenerator
    {
        public static void GetDifficultyConfig(
            HashiDifficulty difficulty,
            out int width,
            out int height,
            out int minIslands,
            out int maxIslands,
            out double extraEdgeChance,
            out double doubleBridgeChance)
        {
            switch (difficulty)
            {
                case HashiDifficulty.Facil:
                    width = 7;
                    height = 7;
                    minIslands = 8;
                    maxIslands = 11;
                    extraEdgeChance = 0.25;
                    doubleBridgeChance = 0.45;
                    break;
                case HashiDifficulty.Media:
                    width = 9;
                    height = 9;
                    minIslands = 13;
                    maxIslands = 18;
                    extraEdgeChance = 0.35;
                    doubleBridgeChance = 0.48;
                    break;
                case HashiDifficulty.Dificil:
                    width = 11;
                    height = 11;
                    minIslands = 17;
                    maxIslands = 23;
                    extraEdgeChance = 0.40;
                    doubleBridgeChance = 0.50;
                    break;
                case HashiDifficulty.Experto:
                default:
                    width = 13;
                    height = 13;
                    minIslands = 22;
                    maxIslands = 29;
                    extraEdgeChance = 0.45;
                    doubleBridgeChance = 0.52;
                    break;
            }
        }

        public static HashiPuzzle Generate(HashiDifficulty difficulty, HashiGameMode mode, int seed)
        {
            GetDifficultyConfig(
                difficulty,
                out int width,
                out int height,
                out int minIslands,
                out int maxIslands,
                out double extraEdgeChance,
                out double doubleBridgeChance);

            // In Contrarreloj, slightly tighten the board size for fast flow.
            if (mode == HashiGameMode.Contrarreloj && width > 7)
            {
                width -= 2;
                height -= 2;
                minIslands = Math.Max(7, minIslands - 5);
                maxIslands = Math.Max(10, maxIslands - 7);
            }

            var rng = new Random(seed);

            for (int attempt = 0; attempt < 140; attempt++)
            {
                int targetIslands = rng.Next(minIslands, maxIslands + 1);
                var puzzle = TryGenerateOnce(
                    width, height, targetIslands, minIslands, difficulty, mode, seed,
                    extraEdgeChance, doubleBridgeChance, rng);

                if (puzzle != null)
                {
                    if (mode == HashiGameMode.Reparacion)
                        ApplyRepairStartingState(puzzle, rng);
                    return puzzle;
                }
            }

            // Guaranteed small fallback puzzle if random attempts ever fail.
            return BuildFallbackPuzzle(difficulty, mode, seed);
        }

        private static HashiPuzzle TryGenerateOnce(
            int width,
            int height,
            int targetIslands,
            int minIslands,
            HashiDifficulty difficulty,
            HashiGameMode mode,
            int seed,
            double extraEdgeChance,
            double doubleBridgeChance,
            Random rng)
        {
            var occupied = new int[width, height];
            for (int x = 0; x < width; x++)
                for (int y = 0; y < height; y++)
                    occupied[x, y] = -1;

            var puzzle = new HashiPuzzle(width, height, difficulty, mode, seed);

            // 1. Place islands with no orthogonal adjacency (min gap of 1 water cell).
            var candidates = new List<(int x, int y)>(width * height);
            for (int x = 0; x < width; x++)
                for (int y = 0; y < height; y++)
                    candidates.Add((x, y));

            Shuffle(candidates, rng);

            // First place a seed island near the center.
            int cx = width / 2 + rng.Next(-1, 2);
            int cy = height / 2 + rng.Next(-1, 2);
            cx = Math.Max(0, Math.Min(width - 1, cx));
            cy = Math.Max(0, Math.Min(height - 1, cy));
            AddIsland(puzzle, occupied, cx, cy);

            // Grow organically so most islands have visible orthogonal neighbors.
            int safety = 0;
            while (puzzle.Islands.Count < targetIslands && safety < 1500)
            {
                safety++;
                int x, y;

                if (rng.NextDouble() < 0.78)
                {
                    // Pick an existing island and step horizontally or vertically by >= 2 cells.
                    var anchor = puzzle.Islands[rng.Next(puzzle.Islands.Count)];
                    bool horizontal = rng.NextDouble() < 0.5;
                    int dir = rng.NextDouble() < 0.5 ? -1 : 1;
                    int dist = rng.Next(2, Math.Max(3, (horizontal ? width : height) / 2 + 1));

                    x = horizontal ? anchor.X + dir * dist : anchor.X;
                    y = horizontal ? anchor.Y : anchor.Y + dir * dist;
                }
                else
                {
                    var pick = candidates[rng.Next(candidates.Count)];
                    x = pick.x;
                    y = pick.y;
                }

                if (x < 0 || x >= width || y < 0 || y >= height) continue;
                if (occupied[x, y] != -1) continue;
                if (HasAdjacentIsland(occupied, width, height, x, y)) continue;

                AddIsland(puzzle, occupied, x, y);
            }

            // Deterministic fallback sweep over shuffled candidates if organic growth stalls.
            if (puzzle.Islands.Count < targetIslands)
            {
                for (int i = 0; i < candidates.Count && puzzle.Islands.Count < targetIslands; i++)
                {
                    var pick = candidates[i];
                    if (occupied[pick.x, pick.y] != -1) continue;
                    if (HasAdjacentIsland(occupied, width, height, pick.x, pick.y)) continue;
                    AddIsland(puzzle, occupied, pick.x, pick.y);
                }
            }

            if (puzzle.Islands.Count < Math.Max(6, minIslands - 3))
                return null;

            // 2. Build all visible orthogonal edges between islands.
            BuildVisibleEdges(puzzle, occupied);
            if (puzzle.Edges.Count < puzzle.Islands.Count - 1)
                return null;

            puzzle.ComputeCrossings();

            // 3. Build a random crossing-free spanning tree while respecting max degree 8.
            var parent = new int[puzzle.Islands.Count];
            var degrees = new int[puzzle.Islands.Count];
            for (int i = 0; i < parent.Length; i++) parent[i] = i;

            var edgeOrder = new List<int>(puzzle.Edges.Count);
            for (int i = 0; i < puzzle.Edges.Count; i++) edgeOrder.Add(i);
            Shuffle(edgeOrder, rng);

            int treeEdges = 0;
            for (int idx = 0; idx < edgeOrder.Count; idx++)
            {
                var edge = puzzle.Edges[edgeOrder[idx]];
                int ra = Find(parent, edge.IslandA);
                int rb = Find(parent, edge.IslandB);
                if (ra == rb) continue;
                if (HasSolutionCrossing(puzzle, edge)) continue;

                int maxAllowed = Math.Min(2, Math.Min(8 - degrees[edge.IslandA], 8 - degrees[edge.IslandB]));
                if (maxAllowed <= 0) continue;

                int count = (maxAllowed == 2 && rng.NextDouble() < doubleBridgeChance) ? 2 : 1;
                edge.SolutionCount = count;
                degrees[edge.IslandA] += count;
                degrees[edge.IslandB] += count;
                parent[ra] = rb;
                treeEdges++;
                if (treeEdges == puzzle.Islands.Count - 1)
                    break;
            }

            if (treeEdges != puzzle.Islands.Count - 1)
                return null;

            // 4. Add optional non-crossing extra edges for richer cycles while respecting max degree 8.
            Shuffle(edgeOrder, rng);
            for (int idx = 0; idx < edgeOrder.Count; idx++)
            {
                var edge = puzzle.Edges[edgeOrder[idx]];
                if (edge.SolutionCount > 0) continue;
                if (HasSolutionCrossing(puzzle, edge)) continue;
                if (rng.NextDouble() > extraEdgeChance) continue;

                int maxAllowed = Math.Min(2, Math.Min(8 - degrees[edge.IslandA], 8 - degrees[edge.IslandB]));
                if (maxAllowed <= 0) continue;

                int count = (maxAllowed == 2 && rng.NextDouble() < doubleBridgeChance) ? 2 : 1;
                edge.SolutionCount = count;
                degrees[edge.IslandA] += count;
                degrees[edge.IslandB] += count;
            }

            // 5. Compute TargetDegree from solution counts and verify no degenerate islands.
            for (int i = 0; i < puzzle.Islands.Count; i++)
            {
                puzzle.Islands[i].SolutionDegree = 0;
                puzzle.Islands[i].TargetDegree = 0;
                puzzle.Islands[i].CurrentDegree = 0;
            }

            for (int i = 0; i < puzzle.Edges.Count; i++)
            {
                var e = puzzle.Edges[i];
                if (e.SolutionCount > 0)
                {
                    puzzle.Islands[e.IslandA].SolutionDegree += e.SolutionCount;
                    puzzle.Islands[e.IslandB].SolutionDegree += e.SolutionCount;
                }
            }

            for (int i = 0; i < puzzle.Islands.Count; i++)
            {
                int deg = puzzle.Islands[i].SolutionDegree;
                if (deg < 1 || deg > 8) return null;
                puzzle.Islands[i].TargetDegree = deg;
            }

            // Rebuild solution connectivity sanity check.
            for (int i = 0; i < puzzle.Edges.Count; i++)
                puzzle.Edges[i].Count = 0;

            return puzzle;
        }

        private static void ApplyRepairStartingState(HashiPuzzle puzzle, Random rng)
        {
            // Fill ~75% of the solution edges, then leave a few missing and optionally add 1-2 wrong bridges.
            var activeEdges = new List<BridgeEdge>();
            for (int i = 0; i < puzzle.Edges.Count; i++)
            {
                if (puzzle.Edges[i].SolutionCount > 0)
                    activeEdges.Add(puzzle.Edges[i]);
            }

            Shuffle(activeEdges, rng);
            int toKeepBroken = Math.Max(2, activeEdges.Count / 4);

            for (int i = 0; i < activeEdges.Count; i++)
            {
                var edge = activeEdges[i];
                if (i < toKeepBroken)
                {
                    edge.Count = edge.SolutionCount == 2 ? (rng.NextDouble() < 0.5 ? 1 : 0) : 0;
                }
                else
                {
                    edge.Count = edge.SolutionCount;
                }
            }

            puzzle.RecalculateDegrees();
        }

        private static void AddIsland(HashiPuzzle puzzle, int[,] occupied, int x, int y)
        {
            int id = puzzle.Islands.Count;
            occupied[x, y] = id;
            puzzle.Islands.Add(new Island
            {
                Id = id,
                X = x,
                Y = y
            });
        }

        private static bool HasAdjacentIsland(int[,] occupied, int width, int height, int x, int y)
        {
            if (x > 0 && occupied[x - 1, y] != -1) return true;
            if (x < width - 1 && occupied[x + 1, y] != -1) return true;
            if (y > 0 && occupied[x, y - 1] != -1) return true;
            if (y < height - 1 && occupied[x, y + 1] != -1) return true;
            return false;
        }

        private static void BuildVisibleEdges(HashiPuzzle puzzle, int[,] occupied)
        {
            for (int i = 0; i < puzzle.Islands.Count; i++)
            {
                var a = puzzle.Islands[i];

                // Scan right for the nearest visible island.
                for (int x = a.X + 1; x < puzzle.Width; x++)
                {
                    int otherId = occupied[x, a.Y];
                    if (otherId != -1)
                    {
                        AddEdge(puzzle, a, puzzle.Islands[otherId], true);
                        break;
                    }
                }

                // Scan down for the nearest visible island.
                for (int y = a.Y + 1; y < puzzle.Height; y++)
                {
                    int otherId = occupied[a.X, y];
                    if (otherId != -1)
                    {
                        AddEdge(puzzle, a, puzzle.Islands[otherId], false);
                        break;
                    }
                }
            }
        }

        private static void AddEdge(HashiPuzzle puzzle, Island a, Island b, bool isHorizontal)
        {
            int id = puzzle.Edges.Count;
            var edge = new BridgeEdge
            {
                Id = id,
                IslandA = a.Id,
                IslandB = b.Id,
                IsHorizontal = isHorizontal,
                MinX = Math.Min(a.X, b.X),
                MaxX = Math.Max(a.X, b.X),
                MinY = Math.Min(a.Y, b.Y),
                MaxY = Math.Max(a.Y, b.Y)
            };
            puzzle.Edges.Add(edge);
            a.EdgeIds.Add(id);
            b.EdgeIds.Add(id);
        }

        private static bool HasSolutionCrossing(HashiPuzzle puzzle, BridgeEdge edge)
        {
            for (int i = 0; i < edge.CrossesEdgeIds.Count; i++)
            {
                if (puzzle.Edges[edge.CrossesEdgeIds[i]].SolutionCount > 0)
                    return true;
            }
            return false;
        }

        private static int Find(int[] parent, int x)
        {
            while (parent[x] != x)
            {
                parent[x] = parent[parent[x]];
                x = parent[x];
            }
            return x;
        }

        private static void Shuffle<T>(List<T> list, Random rng)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                var tmp = list[i];
                list[i] = list[j];
                list[j] = tmp;
            }
        }

        private static HashiPuzzle BuildFallbackPuzzle(HashiDifficulty difficulty, HashiGameMode mode, int seed)
        {
            var puzzle = new HashiPuzzle(7, 7, difficulty, mode, seed);
            var occupied = new int[7, 7];
            for (int x = 0; x < 7; x++)
                for (int y = 0; y < 7; y++)
                    occupied[x, y] = -1;

            AddIsland(puzzle, occupied, 1, 1);
            AddIsland(puzzle, occupied, 5, 1);
            AddIsland(puzzle, occupied, 1, 5);
            AddIsland(puzzle, occupied, 5, 5);
            AddIsland(puzzle, occupied, 3, 1);
            AddIsland(puzzle, occupied, 3, 5);

            BuildVisibleEdges(puzzle, occupied);
            puzzle.ComputeCrossings();

            puzzle.FindEdge(0, 4).SolutionCount = 2;
            puzzle.FindEdge(4, 1).SolutionCount = 1;
            puzzle.FindEdge(0, 2).SolutionCount = 1;
            puzzle.FindEdge(1, 3).SolutionCount = 2;
            puzzle.FindEdge(2, 5).SolutionCount = 2;
            puzzle.FindEdge(5, 3).SolutionCount = 1;

            for (int i = 0; i < puzzle.Edges.Count; i++)
            {
                var e = puzzle.Edges[i];
                puzzle.Islands[e.IslandA].TargetDegree += e.SolutionCount;
                puzzle.Islands[e.IslandB].TargetDegree += e.SolutionCount;
                puzzle.Islands[e.IslandA].SolutionDegree += e.SolutionCount;
                puzzle.Islands[e.IslandB].SolutionDegree += e.SolutionCount;
            }

            return puzzle;
        }
    }
}
