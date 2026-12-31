using System;
using System.Collections.Generic;
using System.Linq;

namespace coursework.Services;

public static class PaginationService
{
    public static int GetTotalPages(
        int totalItems,
        int pageSize)
    {
        if (pageSize <= 0)
        {
            throw new ArgumentException(
                "Page size must be greater than zero.");
        }

        double pageCount = (double)totalItems / pageSize;

        return (int)Math.Ceiling(pageCount);
    }

    public static List<T> GetPage<T>(
        List<T> items,
        int pageNumber,
        int pageSize)
    {
        if (pageNumber < 1)
        {
            throw new ArgumentException(
                "Page number must be at least one.");
        }

        if (pageSize <= 0)
        {
            throw new ArgumentException(
                "Page size must be greater than zero.");
        }

        int itemsToSkip = (pageNumber - 1) * pageSize;

        return items
            .Skip(itemsToSkip)
            .Take(pageSize)
            .ToList();
    }
}
