useEffect(() => {
        fetch('pokemons.json')
            .then(response => response.json())
            .then(data => {
                setPokemonsData(data)
                if (data.length > 0)
                    setSelectedPokemon(data[0])
            })  
    }, [])
