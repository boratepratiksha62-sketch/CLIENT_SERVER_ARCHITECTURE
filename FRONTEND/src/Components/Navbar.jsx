import React from 'react' // rafce  
import { UserLove } from 'iconoir-react';


const Navbar = () => {
    // let name = "Pratixa";


  return (


    <div className='flex justify-between ml-20 mr-20 mt-10'> {/*Here this is an outer div which will act like an parent so that i can give it the property called flex . 
    by doing this our parent container gets flex and all the childrens under it gets horizontally aligned*/}

      <div className='flex gap-8 italic font-bold'> {/*Here we have used flex so that my svg logo and h3 will get horizontally aligned accordingly*/}
        <UserLove color="#000000" height={30} width={30} strokeWidth={2} />
        <h3 className='pt-1 text-xl'>Pratixa Borate</h3>
      </div>


      <div className='flex gap-4 italic font-bold text-base'>
        <div>Home</div>
        <div>About Me</div>
        <div>Projects</div>
        <div>Contact</div>
      </div>

    </div>


    // <div>
    //   {/* <h1>Hello This is my 1st code </h1> */}
    //   <div className = "italic text-3xl m-20 flex items-center justify-center" >
    //         <h1>hello my name is {name}</h1>{/*Dynamic js*/ }
    //   </div>
    // </div>
  )
}

export default Navbar
