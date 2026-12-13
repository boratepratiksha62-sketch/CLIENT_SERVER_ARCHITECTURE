import React from 'react'

const Filter = () => {

     const students = [
        { id: 1, name: "Riya", marks: 82 },
        { id: 2, name: "Aman", marks: 32 },
        { id: 3, name: "Sara", marks: 66 }
    ];

    {/*Now we are using filter on this object were i need to add a filter on marks for students who are greater than 50 accordingly*/}


    const passedStudents = students.filter((item) => item.marks >= 50);


  return (
    <div className='flex justify-center flex-col font-bold mt-30 ml-100'>
      
    <h3>
        Passes Students
    </h3>

    {/* {
        passedStudents.map((item) => (
            <p key={item.id}>
                {item.name} - {item.marks}
            </p>
        ))} */}

        {
            passedStudents.map((item) => (
                <p key={item.id}>
                    {item.name} - {item.marks}
                </p>
        ))}



    </div>
  )
}

export default Filter
