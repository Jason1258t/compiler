#language: ru-RU
Функциональность: Выполнение программ
    Инструкции выполняются по порядку с начала файла.

    Сценарий: пустая программа ничего не выводит
        Пусть дана программа:
        """
        """
        Когда я запускаю программу
        Тогда я не увижу вывода

    Сценарий: программа из одних комментариев ничего не выводит
        Пусть дана программа:
        """
        // Однострочный комментарий
        /* Многострочный
           комментарий */
        """
        Когда я запускаю программу
        Тогда я не увижу вывода

    Сценарий: сложение, умножение и унарный минус
        Пусть дана программа:
        """
        /* Ожидаемый результат: 80 */
        println(10 + 7 * (2 * 3 + 4) + 5 + -5);
        """
        Когда я запускаю программу
        Тогда я увижу строки:
        """
        80
        """

    Сценарий: инструкции выполняются по порядку
        Пусть дана программа:
        """
        println(1);
        println(2);
        println(3);
        """
        Когда я запускаю программу
        Тогда я увижу строки:
        """
        1
        2
        3
        """

    Сценарий: значение выражения-инструкции отбрасывается
        Пусть дана программа:
        """
        2 + 2;
        println(4);
        """
        Когда я запускаю программу
        Тогда я увижу строки:
        """
        4
        """

    Сценарий: сумма двух введённых чисел
        Пусть дана программа:
        """
        println(readInt() + readInt());
        """
        И дан ввод:
        """
        19
        23
        """
        Когда я запускаю программу
        Тогда я увижу строки:
        """
        42
        """

    Сценарий: целая часть и остаток от деления введённых чисел
        Пусть дана программа:
        """
        print(readInt() / 7);
        print(readInt() % 7);
        println(0);
        """
        И дан ввод:
        """
        50
        50
        """
        Когда я запускаю программу
        Тогда я увижу строки:
        """
        710
        """

    Шаблон сценария: CircleSquare — площадь круга с радиусом <радиус>
        Пусть дана программа:
        """
        // Читает радиус круга и печатает целую часть его площади.
        // Число пи приближено дробью 355 / 113.
        fn circleArea(radius: int): int {
            return radius * radius * 355 / 113;
        }

        let radius: int = readInt();
        println(circleArea(radius));
        """
        И дан ввод:
        """
        <радиус>
        """
        Когда я запускаю программу
        Тогда я увижу строки:
        """
        <площадь>
        """

        Примеры:
            | радиус | площадь  |
            | 0      | 0        |
            | 1      | 3        |
            | 10     | 314      |
            | 100    | 31415    |
            | 2000   | 12566371 |

    Шаблон сценария: RectSquare — площадь прямоугольника с вершинами (<x1>, <y1>) и (<x2>, <y2>)
        Пусть дана программа:
        """
        // Читает координаты двух противоположных вершин прямоугольника
        // со сторонами, параллельными осям координат, и печатает его площадь.
        fn length(from: int, to: int): int {
            return abs(to - from);
        }

        fn rectArea(x1: int, y1: int, x2: int, y2: int): int {
            return length(x1, x2) * length(y1, y2);
        }

        let x1: int = readInt();
        let y1: int = readInt();
        let x2: int = readInt();
        let y2: int = readInt();
        println(rectArea(x1, y1, x2, y2));
        """
        И дан ввод:
        """
        <x1>
        <y1>
        <x2>
        <y2>
        """
        Когда я запускаю программу
        Тогда я увижу строки:
        """
        <площадь>
        """

        Примеры:
            | x1 | y1 | x2 | y2 | площадь |
            | 1  | 2  | 4  | -2 | 12      |
            | 4  | -2 | 1  | 2  | 12      |
            | -3 | -3 | 3  | 3  | 36      |
            | 0  | 0  | 0  | 5  | 0       |

    Сценарий: TimeFormat — перевод секунд в часы, минуты и секунды
        Пусть дана программа:
        """
        // Читает число секунд и печатает его в виде часов, минут и секунд.
        fn hours(total: int): int {
            return total / 3600;
        }

        fn minutes(total: int): int {
            return total % 3600 / 60;
        }

        fn seconds(total: int): int {
            return total % 60;
        }

        fn printTime(total: int) {
            println(hours(total));
            println(minutes(total));
            println(seconds(total));
        }

        printTime(readInt());
        """
        И дан ввод:
        """
        3725
        """
        Когда я запускаю программу
        Тогда я увижу строки:
        """
        1
        2
        5
        """

    Шаблон сценария: IsLeapYear — год <год> високосный: <ответ>
        Пусть дана программа:
        """
        // Читает номер года и печатает true, если год високосный по григорианскому календарю, иначе false.
        fn isDivisible(value: int, divisor: int): bool {
            return value % divisor == 0;
        }

        fn isLeapYear(year: int): bool {
            return isDivisible(year, 4) && !isDivisible(year, 100) || isDivisible(year, 400);
        }

        println(isLeapYear(readInt()));
        """
        И дан ввод:
        """
        <год>
        """
        Когда я запускаю программу
        Тогда я увижу строки:
        """
        <ответ>
        """

        Примеры:
            | год  | ответ |
            | 2024 | true  |
            | 2025 | false |
            | 1900 | false |
            | 2000 | true  |
            | 4    | true  |

    Шаблон сценария: Triangle — существует ли треугольник со сторонами <a>, <b>, <c>
        Пусть дана программа:
        """
        // Читает длины трёх отрезков и печатает, можно ли составить из них невырожденный треугольник
        // и будет ли он равносторонним.
        fn isPositive(a: int, b: int, c: int): bool {
            return a > 0 && b > 0 && c > 0;
        }

        fn isTriangle(a: int, b: int, c: int): bool {
            return isPositive(a, b, c) && a < b + c && b < a + c && c < a + b;
        }

        let a: int = readInt();
        let b: int = readInt();
        let c: int = readInt();
        let exists: bool = isTriangle(a, b, c);
        println(exists);
        println(exists && a == b && b == c);
        """
        И дан ввод:
        """
        <a>
        <b>
        <c>
        """
        Когда я запускаю программу
        Тогда я увижу строки:
        """
        <существует>
        <равносторонний>
        """

        Примеры:
            | a | b  | c | существует | равносторонний |
            | 3 | 4  | 5 | true       | false          |
            | 2 | 2  | 2 | true       | true           |
            | 1 | 2  | 3 | false      | false          |
            | 0 | 0  | 0 | false      | false          |
            | 1 | 10 | 1 | false      | false          |

    Шаблон сценария: Factorial — факториал числа <n>, вычисленный в цикле
        Пусть дана программа:
        """
        // Читает число N и печатает N!.
        fn factorial(n: int): int {
            let result: int = 1;
            for (let i: int = 2; i <= n; i = i + 1) {
                result = result * i;
            }
            return result;
        }

        println(factorial(readInt()));
        """
        И дан ввод:
        """
        <n>
        """
        Когда я запускаю программу
        Тогда я увижу строки:
        """
        <факториал>
        """

        Примеры:
            | n  | факториал |
            | 0  | 1         |
            | 1  | 1         |
            | 6  | 720       |
            | 10 | 3628800   |

    Шаблон сценария: Fibonacci — <n>-е число Фибоначчи
        Пусть дана программа:
        """
        // Читает число N и печатает N-е число Фибоначчи: F(0) = 0, F(1) = 1, F(n) = F(n - 1) + F(n - 2).
        fn fibonacci(n: int): int {
            let previous: int = 0;
            let current: int = 1;
            if (n == 0) {
                return 0;
            }
            for (let i: int = 1; i < n; i = i + 1) {
                let next: int = previous + current;
                previous = current;
                current = next;
            }
            return current;
        }

        println(fibonacci(readInt()));
        """
        И дан ввод:
        """
        <n>
        """
        Когда я запускаю программу
        Тогда я увижу строки:
        """
        <число>
        """

        Примеры:
            | n  | число      |
            | 0  | 0          |
            | 1  | 1          |
            | 2  | 1          |
            | 10 | 55         |
            | 46 | 1836311903 |

    Шаблон сценария: IsPrime — простота числа <n>
        Пусть дана программа:
        """
        // Читает число N и печатает 1, если оно простое, иначе 0.
        // Достаточно проверить делители от 2 до квадратного корня из N.
        fn isPrime(n: int): bool {
            if (n < 2) {
                return false;
            }
            let isPrime: bool = true;
            for (let d: int = 2; d <= n / d; d = d + 1) {
                if (n % d == 0) {
                    isPrime = false;
                    break;
                }
            }
            return isPrime;
        }

        if (isPrime(readInt())) {
            println(1);
        } else {
            println(0);
        }
        """
        И дан ввод:
        """
        <n>
        """
        Когда я запускаю программу
        Тогда я увижу строки:
        """
        <ответ>
        """

        Примеры:
            | n          | ответ |
            | 1          | 0     |
            | 2          | 1     |
            | 9          | 0     |
            | 97         | 1     |
            | 7919       | 1     |
            | 2147483647 | 1     |
            | 2147483646 | 0     |

    Шаблон сценария: SieveOfEratosthenes — простые числа до <n>
        Пусть дана программа:
        """
        // Читает натуральное число N и печатает через пробел все простые числа, не превышающие N.
        type Flags = bool[];

        fn findPrimes(n: int): int[] {
            // Элемент с индексом i равен true, пока число i не вычеркнуто из решета.
            let isPrime: Flags = newArray(n + 1, true);

            // Составное число, не превышающее N, имеет простой делитель не больше квадратного корня из N.
            for (let p: int = 2; p <= n / p; p = p + 1) {
                if (isPrime[p]) {
                    // Кратные меньше p * p уже вычеркнуты при обработке меньших простых чисел.
                    for (let multiple: int = p * p; multiple <= n; multiple = multiple + p) {
                        isPrime[multiple] = false;
                    }
                }
            }

            let count: int = 0;
            for (let i: int = 2; i <= n; i = i + 1) {
                if (isPrime[i]) {
                    count = count + 1;
                }
            }

            let primes: int[] = newArray(count, 0);
            let next: int = 0;
            for (let i: int = 2; i <= n; i = i + 1) {
                if (isPrime[i]) {
                    primes[next] = i;
                    next = next + 1;
                }
            }
            return primes;
        }

        fn join(numbers: int[], separator: str): str {
            let result: str = "";
            for (let i: int = 0; i < len(numbers); i = i + 1) {
                if (i > 0) {
                    result = result + separator;
                }
                result = result + toStr(numbers[i]);
            }
            return result;
        }

        println(join(findPrimes(readInt()), " "));
        """
        И дан ввод:
        """
        <n>
        """
        Когда я запускаю программу
        Тогда я увижу строки:
        """
        <простые>
        """

        Примеры:
            | n   | простые                                                                |
            | 2   | 2                                                                      |
            | 11  | 2 3 5 7 11                                                             |
            | 25  | 2 3 5 7 11 13 17 19 23                                                 |
            | 30  | 2 3 5 7 11 13 17 19 23 29                                              |
            | 100 | 2 3 5 7 11 13 17 19 23 29 31 37 41 43 47 53 59 61 67 71 73 79 83 89 97 |

    Шаблон сценария: GCD — наибольший общий делитель чисел <a> и <b>
        Пусть дана программа:
        """
        // Читает два числа и печатает их НОД, вычисленный алгоритмом Евклида.
        fn gcd(a: int, b: int): int {
            a = abs(a);
            b = abs(b);
            while (b != 0) {
                let remainder: int = a % b;
                a = b;
                b = remainder;
            }
            return a;
        }

        println(gcd(readInt(), readInt()));
        """
        И дан ввод:
        """
        <a>
        <b>
        """
        Когда я запускаю программу
        Тогда я увижу строки:
        """
        <нод>
        """

        Примеры:
            | a   | b   | нод |
            | 12  | 18  | 6   |
            | 18  | 12  | 6   |
            | 17  | 5   | 1   |
            | 0   | 7   | 7   |
            | -24 | 36  | 12  |

    Шаблон сценария: SumDigits — сумма цифр числа <n>
        Пусть дана программа:
        """
        // Читает число и печатает сумму цифр его десятичной записи.
        fn sumDigits(n: int): int {
            let sum: int = 0;
            n = abs(n);
            while (n > 0) {
                sum = sum + n % 10;
                n = n / 10;
            }
            return sum;
        }

        println(sumDigits(readInt()));
        """
        И дан ввод:
        """
        <n>
        """
        Когда я запускаю программу
        Тогда я увижу строки:
        """
        <сумма>
        """

        Примеры:
            | n          | сумма |
            | 0          | 0     |
            | 7          | 7     |
            | 12345      | 15    |
            | -909       | 18    |
            | 2147483647 | 46    |

    Шаблон сценария: Pow — возведение <a> в степень <b> умножением в цикле
        Пусть дана программа:
        """
        // Читает числа A и B и печатает A в целочисленной степени B, B >= 0.
        fn pow(base: int, exponent: int): int {
            let result: int = 1;
            for (let i: int = 0; i < exponent; i = i + 1) {
                result = result * base;
            }
            return result;
        }

        println(pow(readInt(), readInt()));
        """
        И дан ввод:
        """
        <a>
        <b>
        """
        Когда я запускаю программу
        Тогда я увижу строки:
        """
        <степень>
        """

        Примеры:
            | a  | b  | степень    |
            | 2  | 10 | 1024       |
            | 3  | 0  | 1          |
            | -2 | 3  | -8         |
            | 2  | 30 | 1073741824 |

    Шаблон сценария: Sqrt — квадратный корень из <x> методом Ньютона
        Пусть дана программа:
        """
        // Читает неотрицательное число X и печатает квадратный корень из него, вычисленный методом Ньютона.
        fn sqrt(x: float): float {
            if (x == 0.0) {
                return 0.0;
            }
            let guess: float = max(x, 1.0);
            while (true) {
                let next: float = (guess + x / guess) / 2.0;
                if (next >= guess) {
                    break;
                }
                guess = next;
            }
            return guess;
        }

        println(sqrt(readFloat()));
        """
        И дан ввод:
        """
        <x>
        """
        Когда я запускаю программу
        Тогда я увижу строки:
        """
        <корень>
        """

        Примеры:
            | x       | корень             |
            | 0       | 0.0                |
            | 1       | 1.0                |
            | 4       | 2.0                |
            | 2       | 1.414213562373095  |
            | 0.25    | 0.5                |
            | 1000000 | 1000.0             |

    Шаблон сценария: QuadraticEquation — уравнение <a>x² + <b>x + <c> = 0
        Пусть дана программа:
        """
        // Читает коэффициенты квадратного уравнения A, B и C, где A не равно 0.
        // Печатает число корней, затем сами корни в порядке возрастания.
        fn sqrt(x: float): float {
            if (x == 0.0) {
                return 0.0;
            }
            let guess: float = max(x, 1.0);
            while (true) {
                let next: float = (guess + x / guess) / 2.0;
                if (next >= guess) {
                    break;
                }
                guess = next;
            }
            return guess;
        }

        let a: float = readFloat();
        let b: float = readFloat();
        let c: float = readFloat();
        let discriminant: float = b * b - 4.0 * a * c;
        if (discriminant < 0.0) {
            println(0);
        } else if (discriminant == 0.0) {
            println(1);
            println(-b / (2.0 * a));
        } else {
            let root: float = sqrt(discriminant);
            let x1: float = (-b - root) / (2.0 * a);
            let x2: float = (-b + root) / (2.0 * a);
            println(2);
            println(min(x1, x2));
            println(max(x1, x2));
        }
        """
        И дан ввод:
        """
        <a>
        <b>
        <c>
        """
        Когда я запускаю программу
        Тогда я увижу строки:
        """
        <вывод>
        """

        Примеры:
            | a  | b  | c  | вывод           |
            | 1  | 0  | 1  | 0               |
            | 1  | -2 | 1  | 1\n1.0         |
            | 1  | -3 | 2  | 2\n1.0\n2.0    |
            | -2 | 0  | 8  | 2\n-2.0\n2.0   |
            | 2  | 1  | 0  | 2\n-0.5\n0.0   |