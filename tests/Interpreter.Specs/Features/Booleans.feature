#language: ru-RU
Функциональность: Тип bool и логические операции
    Логические значения true и false, операции сравнения, логические операции
    с вычислением по короткой схеме.

    Шаблон сценария: вычисление выражения <выражение>
        Пусть дана программа:
        """
        print(<выражение>);
        """
        Когда я запускаю программу
        Тогда я увижу текст "<результат>"

        Примеры: литералы
            | выражение | результат |
            | true      | true      |
            | false     | false     |
            | (true)    | true      |

        Примеры: логическое отрицание
            | выражение | результат |
            | !true     | false     |
            | !false    | true      |
            | !!true    | true      |
            | !(1 < 2)  | false     |

        Примеры: логическое И
            | выражение      | результат |
            | false && false | false     |
            | false && true  | false     |
            | true && false  | false     |
            | true && true   | true      |

        Примеры: логическое ИЛИ
            | выражение      | результат |
            | false \|\| false | false   |
            | false \|\| true  | true    |
            | true \|\| false  | true    |
            | true \|\| true   | true    |

        Примеры: сравнение целых чисел
            | выражение   | результат |
            | 1 < 2       | true      |
            | 2 < 1       | false     |
            | 2 < 2       | false     |
            | 2 <= 2      | true      |
            | 3 <= 2      | false     |
            | 3 > 2       | true      |
            | 2 > 2       | false     |
            | 2 >= 2      | true      |
            | 1 >= 2      | false     |
            | 5 == 5      | true      |
            | 5 == 6      | false     |
            | 5 != 6      | true      |
            | 5 != 5      | false     |
            | -1 < 0      | true      |
            | -2147483647 - 1 < 2147483647 | true |

        Примеры: сравнение логических значений
            | выражение      | результат |
            | true == true   | true      |
            | true == false  | false     |
            | false != true  | true      |
            | false != false | false     |

        Примеры: приоритет операций
            | выражение                        | результат |
            | 1 + 2 * 3 == 7                   | true      |
            | 1 < 2 == 3 < 4                   | true      |
            | 1 < 2 == true                    | true      |
            | true \|\| false && false         | true      |
            | (true \|\| false) && false       | false     |
            | !false && 1 > 0                  | true      |
            | 1 == 1 && 2 != 2 \|\| 3 >= 3     | true      |
            | !(1 == 1 && 2 == 2)              | false     |

    Сценарий: переменные и параметры типа bool
        Пусть дана программа:
        """
        fn implies(a: bool, b: bool): bool {
            return !a || b;
        }

        let raining: bool = true;
        let umbrella: bool = false;
        println(implies(raining, umbrella));
        umbrella = true;
        println(implies(raining, umbrella));
        raining = umbrella = false;
        println(raining == umbrella);
        """
        Когда я запускаю программу
        Тогда я увижу строки:
        """
        false
        true
        true
        """

    Сценарий: функция возвращает результат сравнения
        Пусть дана программа:
        """
        fn isEven(n: int): bool {
            return n % 2 == 0;
        }

        println(isEven(10));
        println(isEven(-7));
        println(isEven(0) && !isEven(1));
        """
        Когда я запускаю программу
        Тогда я увижу строки:
        """
        true
        false
        true
        """

    Сценарий: логическое И не вычисляет правый операнд, если левый ложен
        Пусть дана программа:
        """
        fn trace(value: bool): bool {
            print(1);
            return value;
        }

        println(false && trace(true));
        println(true && trace(false));
        """
        Когда я запускаю программу
        Тогда я увижу строки:
        """
        false
        1false
        """

    Сценарий: логическое ИЛИ не вычисляет правый операнд, если левый истинен
        Пусть дана программа:
        """
        fn trace(value: bool): bool {
            print(1);
            return value;
        }

        println(true || trace(false));
        println(false || trace(true));
        """
        Когда я запускаю программу
        Тогда я увижу строки:
        """
        true
        1true
        """

    Сценарий: вычисление по короткой схеме защищает от деления на ноль
        Пусть дана программа:
        """
        let d: int = 0;
        println(d != 0 && 10 / d > 1);
        println(d == 0 || 10 / d > 1);
        """
        Когда я запускаю программу
        Тогда я увижу строки:
        """
        false
        true
        """

    Сценарий: операнды сравнения вычисляются слева направо
        Пусть дана программа:
        """
        fn trace(x: int): int {
            print(x);
            return x;
        }

        println(trace(1) < trace(2));
        """
        Когда я запускаю программу
        Тогда я увижу строки:
        """
        12true
        """
