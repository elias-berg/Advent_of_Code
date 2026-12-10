package main

import (
	"fmt"
	"os"
)

// TODO: Add in timers!

func main() {
	data, error := os.ReadFile("input.txt")
	if error != nil {
		fmt.Println(error.Error())
		return
	}
	fmt.Println(data)
}
