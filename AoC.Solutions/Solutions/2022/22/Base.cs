using System.Numerics;
using AoC.Solutions.Common;
using AoC.Solutions.Exceptions;
using AoC.Solutions.Extensions;
using AoC.Solutions.Infrastructure;

namespace AoC.Solutions.Solutions._2022._22;

public abstract class Base : Solution
{
    public override string Description => "Monkey map";

    protected bool IsCube { get; set; }

    private readonly record struct Orientation(Vector3 Right, Vector3 Down, Vector3 Normal);

    private readonly record struct Transition(int X, int Y, char Direction);

    private Transition[,,] _cubeEdges;

    private static readonly char[] Directions = ['R', 'D', 'L', 'U'];

    private char[,] _map;

    private int _width;

    private int _height;

    private string _path;

    private Point _position;

    private char _direction = 'R';

    protected void ParseInput()
    {
        int y;

        for (y = 0; y < Input.Length; y++)
        {
            var line = Input[y];

            if (string.IsNullOrWhiteSpace(line))
            {
                break;
            }

            if (line.Length > _width)
            {
                _width = line.Length;
            }
        }

        _height = y;

        _map = new char[_width, _height];

        for (y = 0; y < _height; y++)
        {
            var line = Input[y];

            for (var x = 0; x < line.Length; x++)
            {
                if (_position == null && line[x] == '.')
                {
                    _position = new Point(x, y);
                }

                if (line[x] != ' ')
                {
                    _map[x, y] = line[x];
                }
            }
        }

        _path = Input[y + 1];
    }

    protected void WalkPath()
    {
        if (IsCube)
        {
            BuildCube();
        }

        var previous = 0;

        for (var i = 0; i < _path.Length; i++)
        {
            if (_path[i] > '9' || i == _path.Length - 1)
            {
                var length = i == _path.Length - 1 ? int.FastParse(_path[previous..]) : int.FastParse(_path.Substring(previous, i - previous));

                Walk(length);

                if (i == _path.Length - 1)
                {
                    break;
                }

                _direction = (_direction, _path[i]) switch
                {
                    ('R', 'R') => 'D',
                    ('D', 'R') => 'L',
                    ('L', 'R') => 'U',
                    ('U', 'R') => 'R',
                    ('R', 'L') => 'U',
                    ('D', 'L') => 'R',
                    ('L', 'L') => 'D',
                    ('U', 'L') => 'L',
                    _ => throw new PuzzleException("Don't know how to turn.")
                };

                previous = i + 1;
            }
        }
    }

    protected int GetSolution()
    {
        var facing = _direction switch
        {
            'R' => 0,
            'D' => 1,
            'L' => 2,
            'U' => 3,
            _ => throw new PuzzleException("Don't know where I'm facing.")
        };

        return 1_000 * (_position.Y + 1) + 4 * (_position.X + 1) + facing;
    }

    private void Walk(int length)
    {
        while (length > 0)
        {
            var (xD, yD) = _direction switch
            {
                'R' => (1, 0),
                'D' => (0, 1),
                'L' => (-1, 0),
                'U' => (0, -1),
                _ => throw new PuzzleException("Don't know where to turn.")
            };

            var previousPosition = new Point(_position);

            var position = MoveOneStep(previousPosition, xD, yD);

            if (IsCube && (position.X < 0 || position.X == _width || position.Y < 0 || position.Y == _height || _map[position.X, position.Y] == '\0'))
            {
                length = Teleport3D(length);

                continue;
            }

            var tile = _map[position.X, position.Y];

            switch (tile)
            {
                case '.':
                    _position = position;

                    length--;

                    continue;
                case '#':
                    return;
                default:
                    length = TeleportFlat(position, xD, yD, length);
                    break;
            }
        }
    }

    private int TeleportFlat(Point point, int xD, int yD, int length)
    {
        while (true)
        {
            point = MoveOneStep(point, xD, yD);

            if (_map[point.X, point.Y] == '#')
            {
                return 0;
            }

            if (_map[point.X, point.Y] == '.')
            {
                _position = point;

                length--;

                break;
            }
        }

        return length;
    }

    private int Teleport3D(int length)
    {
        var transition = _cubeEdges[_position.X, _position.Y, DirectionIndex(_direction)];

        if (_map[transition.X, transition.Y] == '#')
        {
            return 0;
        }

        _position = new Point(transition.X, transition.Y);

        _direction = transition.Direction;

        return length - 1;
    }

    private void BuildCube()
    {
        var tileCount = 0;

        foreach (var tile in _map)
        {
            if (tile != '\0')
            {
                tileCount++;
            }
        }

        var size = (int) Math.Sqrt(tileCount / 6.0);

        if (size == 0 || 6 * size * size != tileCount)
        {
            throw new PuzzleException("Invalid cube size.");
        }

        var faces = new HashSet<(int X, int Y)>();

        for (var y = 0; y < _height; y += size)
        {
            for (var x = 0; x < _width; x += size)
            {
                if (_map[x, y] != '\0')
                {
                    faces.Add((x / size, y / size));
                }
            }
        }

        if (faces.Count != 6)
        {
            throw new PuzzleException("Expected six cube faces.");
        }

        var orientations = new Dictionary<(int X, int Y), Orientation>();

        var start = faces.First();

        orientations.Add(start, new Orientation(Vector3.UnitX, Vector3.UnitY, Vector3.UnitZ));

        var queue = new Queue<(int X, int Y)>();

        queue.Enqueue(start);

        while (queue.TryDequeue(out var face))
        {
            var orientation = orientations[face];

            for (var direction = 0; direction < 4; direction++)
            {
                var neighbour = Neighbour(face, direction);

                if (!faces.Contains(neighbour))
                {
                    continue;
                }

                var folded = Fold(orientation, direction);

                if (orientations.TryGetValue(neighbour, out var existing))
                {
                    if (existing != folded)
                    {
                        throw new PuzzleException("Inconsistent cube net.");
                    }

                    continue;
                }

                orientations.Add(neighbour, folded);

                queue.Enqueue(neighbour);
            }
        }

        if (orientations.Count != 6 ||
            orientations.Values.Select(o => o.Normal).Distinct().Count() != 6)
        {
            throw new PuzzleException("Invalid cube net.");
        }

        var byNormal = orientations.ToDictionary(pair => pair.Value.Normal, pair => pair.Key);

        _cubeEdges = new Transition[_width, _height, 4];

        foreach (var (face, orientation) in orientations)
        {
            for (var direction = 0; direction < 4; direction++)
            {
                if (faces.Contains(Neighbour(face, direction)))
                {
                    continue;
                }

                var target = byNormal[GetVector(orientation, direction)];

                var targetOrientation = orientations[target];

                // After crossing the fold, forward points opposite the old face normal.
                var newDirection = 0;

                while (newDirection < 4 && GetVector(targetOrientation, newDirection) != -orientation.Normal)
                {
                    newDirection++;
                }

                if (newDirection == 4)
                {
                    throw new PuzzleException("Invalid cube transition.");
                }

                var entry = (newDirection + 2) & 3;

                var sourceTangent = (direction & 1) == 0 ? orientation.Down : orientation.Right;

                var targetTangent = (entry & 1) == 0 ? targetOrientation.Down : targetOrientation.Right;

                var reverse = sourceTangent == -targetTangent;

                for (var offset = 0; offset < size; offset++)
                {
                    var source = EdgePosition(face, direction, offset, size);

                    var destination = EdgePosition(target, entry, reverse ? size - 1 - offset : offset, size);

                    _cubeEdges[source.X, source.Y, direction] = new Transition(
                        destination.X, destination.Y, Directions[newDirection]);
                }
            }
        }
    }

    private static int DirectionIndex(char direction)
    {
        return direction switch
        {
            'R' => 0,
            'D' => 1,
            'L' => 2,
            'U' => 3,
            _ => throw new PuzzleException("Invalid direction.")
        };
    }

    private static (int X, int Y) Neighbour((int X, int Y) face, int direction)
    {
        return direction switch
        {
            0 => (face.X + 1, face.Y),
            1 => (face.X, face.Y + 1),
            2 => (face.X - 1, face.Y),
            3 => (face.X, face.Y - 1),
            _ => throw new PuzzleException("Invalid direction.")
        };
    }

    private static Orientation Fold(Orientation o, int direction)
    {
        return direction switch
        {
            0 => new Orientation(-o.Normal, o.Down, o.Right),
            1 => new Orientation(o.Right, -o.Normal, o.Down),
            2 => new Orientation(o.Normal, o.Down, -o.Right),
            3 => new Orientation(o.Right, o.Normal, -o.Down),
            _ => throw new PuzzleException("Invalid direction.")
        };
    }

    private static Vector3 GetVector(Orientation o, int direction)
    {
        return direction switch
        {
            0 => o.Right,
            1 => o.Down,
            2 => -o.Right,
            3 => -o.Down,
            _ => throw new PuzzleException("Invalid direction.")
        };
    }

    private static (int X, int Y) EdgePosition((int X, int Y) face, int edge, int offset, int size)
    {
        var x = face.X * size;

        var y = face.Y * size;

        return edge switch
        {
            0 => (x + size - 1, y + offset),
            1 => (x + offset, y + size - 1),
            2 => (x, y + offset),
            3 => (x + offset, y),
            _ => throw new PuzzleException("Invalid edge.")
        };
    }

    private Point MoveOneStep(Point point, int xD, int yD)
    {
        var newPoint = new Point(point);

        newPoint.X += xD;
        newPoint.Y += yD;

        if (IsCube)
        {
            return newPoint;
        }

        if (newPoint.X < 0)
        {
            newPoint.X = _width - 1;
        }

        if (newPoint.X == _width)
        {
            newPoint.X = 0;
        }

        if (newPoint.Y < 0)
        {
            newPoint.Y = _height - 1;
        }

        if (newPoint.Y == _height)
        {
            newPoint.Y = 0;
        }

        return newPoint;
    }
}