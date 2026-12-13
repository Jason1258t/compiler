namespace Execution;

/// <summary>
///  Инструкция, которая прерывает выполнение тела цикла.
/// </summary>
internal enum LoopJump
{
    /// <summary>
    ///  Тело цикла выполняется без прерывания.
    /// </summary>
    None,

    /// <summary>
    ///  Инструкция <c>break</c>: цикл завершается.
    /// </summary>
    Break,

    /// <summary>
    ///  Инструкция <c>continue</c>: начинается следующая итерация цикла.
    /// </summary>
    Continue,
}