using AdventOfCode.Common;

namespace AdventOfCode.Y2026.Days;

public class Day02(string fileName) : AdventOfCodeDay(fileName) {
    private readonly char[] _waypoints = ['r', 'o', 'y', 'g', 'b', 'v'];
    
    public override void Part01() {
        var totalDistance = 0;
        
        var idx = 0;
        foreach (var command in InputString) {
            var (distance, newIdx) = DistanceToWaypoint(command, idx);
            
            Log($"'{command}' (distance {distance})");

            totalDistance += distance;
            idx = newIdx;
        }
        
        Log($"Part 2 Result: {totalDistance}");
    }

    public override void Part02() {
        var commands = InputString.ToCharArray().ToList();
        var executed = new List<char>();

        var totalDistance = 0;
        var idx = 0;
        while (commands.Count > 0) {
            char? cmd = null;
            var maxDistance = 0;
            var newIdx = 0;
            
            // Check which cmd is possible and which causes the furthest distance
            foreach (var possibleCmd in _waypoints) {
                if (!commands.Contains(possibleCmd)) {
                    continue;
                }
                
                var (distance, maybeNewIdx) = DistanceToWaypoint(possibleCmd, idx);

                if (distance > maxDistance) {
                    cmd = possibleCmd;
                    newIdx = maybeNewIdx;
                    maxDistance = distance;
                }
            }

            if (!cmd.HasValue) {
                throw new Exception("No suitable cmd found");
            }

            totalDistance += maxDistance;
            commands.Remove(cmd.Value);
            executed.Add(cmd.Value);
            
            Log($"[Part 2] (at {_waypoints[idx]}) cmd {cmd} (distance {maxDistance})");

            idx = newIdx;
        }
        Log($"[Part 2] Executed: {string.Join(',', executed)}");
        Log($"[Part 2] Distance {totalDistance}");
    }

    // Returns distance + current index
    private (int, int) DistanceToWaypoint(char waypoint, int from) {
        if (from >= _waypoints.Length) {
            throw new ArgumentOutOfRangeException($"index {from} is too high (list is {_waypoints.Length} long)");
        }

        var (idx, _) = _waypoints.Index().First(w => w.Item == waypoint);

        var diff = idx - from;

        if (diff < 1) {
            diff = _waypoints.Length + diff;
        }

        return (diff, idx);
    }
}