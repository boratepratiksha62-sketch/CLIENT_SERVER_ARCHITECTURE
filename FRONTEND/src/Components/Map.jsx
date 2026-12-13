import React from 'react'

const Map = () => { {/*Here we are going to see the example of mao in simple terms . were we user map on objects and a list of items to show on screen . 
    suppose if we have a lot of items present to show then we use map instead
    and to pick up only several items then we use filter on it accordignly  */}

    // const fruits = ["Apple", "banana", "Mango"];

    const students = [
        { id: 1, name: "Riya", marks: 82 },
        { id: 2, name: "Aman", marks: 32 },
        { id: 3, name: "Sara", marks: 66 }
    ];


  return (
    <div className='flex justify-center mt-30 font-bold'>
    
    {/* 
        <ul>
            {
                fruits.map((items) => (
                    <li key={items}>  {items} </li>
                ))}
        </ul> */}


    {
        students.map((item) => (
            <p key={item.id} >
                {item.name} - {item.marks}
            </p>
        ))}








    </div>
  )
}

export default Map
