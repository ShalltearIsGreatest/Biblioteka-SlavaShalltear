#include <Windows.h>

extern "C" __declspec(dllexport) int __stdcall Add(int a, int b) {
    return a + b;
}

extern "C" __declspec(dllexport) int __stdcall Subtract(int a, int b) {
    return a - b;
}

extern "C" __declspec(dllexport) int __stdcall Multiply(int a, int b) {
    return a * b;
}

extern "C" __declspec(dllexport) double __stdcall Delit(int a, int b) {
    if (b == 0) {
        SetLastError(ERROR_INVALID_PARAMETER);//Защита. Слава Шалтир!
        return 0.0;
    }
    return static_cast<double>(a) / b;
}
