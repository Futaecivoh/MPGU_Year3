class Author:
    def __init__(self, full_name, bio):
        self.full_name = full_name   
        self.bio = bio              
        self.works = []            

    def add_publication(self, publication):
        self.works.append(publication)  

class Publication:
    def __init__(self, isbn, genre, author):
        self.isbn = isbn       
        self.genre = genre    
        self.author = author 
        author.add_publication(self)

class Library:
    def __init__(self, name, location):
        self.name = name            
        self.location = location    
        self.collection = []         

    def add_publication(self, publication):
        self.collection.append(publication)

    def show_collection(self):
        print(f"Библиотека {self.name} ({self.location}):")
        for pub in self.collection:
            print(f"  ISBN: {pub.isbn}, Жанр: {pub.genre}, Автор: {pub.author.full_name}")


author1 = Author("Лев Толстой", "Русский писатель")
author2 = Author("Агата Кристи", "Британская писательница")

book1 = Publication("978-5-17-093845-9", "Роман", author1)
book2 = Publication("978-5-699-12345-6", "Детектив", author2)

lib = Library("Центральная библиотека", "Москва")

lib.add_publication(book1)
lib.add_publication(book2)

lib.show_collection()

def main():
    if __name__ == '__main__':
     main()