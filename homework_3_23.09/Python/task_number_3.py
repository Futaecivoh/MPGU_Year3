class Instrument:    
    def __init__(self, instrument_name, material):
        self.instrument_name = instrument_name
        self.material = material
    
    def play_mask(self):
        return f"Playing {self.instrument_name}"

class Piano(Instrument):

    def __init__(self, instrument_name, material, key_count):
        super().__init__(instrument_name, material)
        self.key_count = key_count
    
    def play_mask(self):
        return f"Playing {self.instrument_name} on {self.key_count} keys."

class Guitar(Instrument):
    
    def __init__(self, instrument_name, material, string_count):
        super().__init__(instrument_name, material)
        self.string_count = string_count
    
    def play_mask(self):
        return f"Playing {self.instrument_name} with {self.string_count} strings."

def main():
    piano = Piano("Grand Piano", "Wood", 88)
    guitar = Guitar("Acoustic Guitar", "Wood", 6)
    
    print(piano.play_mask())
    print(guitar.play_mask())                                                           
if __name__ == "__main__":
    main()
