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
        // TODO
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