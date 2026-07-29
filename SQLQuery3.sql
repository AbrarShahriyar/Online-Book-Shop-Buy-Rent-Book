select * from Book;







UPDATE Book
SET 
    BookTitle = 'Sawwa shabab',
    Author = 'sawwa',
    Quantity = 10,
    Price = 500,
    Categories = 'Nobel',
    Status = 'Available',
    SellerID = 2
WHERE BookID = 2;
