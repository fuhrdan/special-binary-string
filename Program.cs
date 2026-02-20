//*****************************************************************************
//** 761. Special Binary String                                     leetcode **
//*****************************************************************************
//** A balance of ones and zeros in quiet embrace,
//** Each special string found in its rightful place.
//** Sorted to crown the lexicographic throne,
//** Recursion builds the largest from pieces alone.
//*****************************************************************************

typedef struct
{
    char** data;
    int size;
    int capacity;
} StringArray;

static void initArray(StringArray* arr)
{
    arr->size = 0;
    arr->capacity = 4;
    arr->data = (char**)malloc(sizeof(char*) * arr->capacity);
}

static void pushBack(StringArray* arr, char* str)
{
    if (arr->size == arr->capacity)
    {
        arr->capacity *= 2;
        arr->data = (char**)realloc(arr->data, sizeof(char*) * arr->capacity);
    }
    arr->data[arr->size++] = str;
}

static int compareDesc(const void* a, const void* b)
{
    char* const* s1 = (char* const*)a;
    char* const* s2 = (char* const*)b;
    return strcmp(*s2, *s1);  // reverse for descending
}

/* ---------- Recursive solution ---------- */

char* makeLargestSpecial(char* s)
{
    int length;
    int balance;
    int startPos;
    int currentPos;
    StringArray specialSubstrings;
    char* result;
    int totalLength;
    int i;
    int offset;

    if (s == NULL)
    {
        return NULL;
    }

    length = (int)strlen(s);

    if (length == 0)
    {
        result = (char*)malloc(1);
        result[0] = '\0';
        return result;
    }

    initArray(&specialSubstrings);

    balance = 0;
    startPos = 0;

    for (currentPos = 0; currentPos < length; currentPos++)
    {
        if (s[currentPos] == '1')
        {
            balance++;
        }
        else
        {
            balance--;
        }

        if (balance == 0)
        {
            int innerLength = currentPos - startPos - 1;

            char* innerPart = (char*)malloc(innerLength + 1);
            memcpy(innerPart, s + startPos + 1, innerLength);
            innerPart[innerLength] = '\0';

            char* processedInner = makeLargestSpecial(innerPart);
            free(innerPart);

            int newLen = (int)strlen(processedInner) + 2;
            char* wrapped = (char*)malloc(newLen + 1);

            wrapped[0] = '1';
            strcpy(wrapped + 1, processedInner);
            wrapped[newLen - 1] = '0';
            wrapped[newLen] = '\0';

            free(processedInner);

            pushBack(&specialSubstrings, wrapped);

            startPos = currentPos + 1;
        }
    }

    qsort(
        specialSubstrings.data,
        specialSubstrings.size,
        sizeof(char*),
        compareDesc
    );

    totalLength = 0;
    for (i = 0; i < specialSubstrings.size; i++)
    {
        totalLength += (int)strlen(specialSubstrings.data[i]);
    }

    result = (char*)malloc(totalLength + 1);
    offset = 0;

    for (i = 0; i < specialSubstrings.size; i++)
    {
        int subLen = (int)strlen(specialSubstrings.data[i]);
        memcpy(result + offset, specialSubstrings.data[i], subLen);
        offset += subLen;
        free(specialSubstrings.data[i]);
    }

    result[offset] = '\0';

    free(specialSubstrings.data);

    return result;
}